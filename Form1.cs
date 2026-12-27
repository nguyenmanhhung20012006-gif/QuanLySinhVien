using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien;

public partial class Form1 : Form
{
    private int selectedId;

    public Form1()
    {
        InitializeComponent();
        Load += Form1_Load;
        btnThem.Click += btnThem_Click;
        btnSua.Click += btnSua_Click;
        btnXoa.Click += btnXoa_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        btnThemKhoa.Click += btnThemKhoa_Click;
        btnXoaKhoa.Click += btnXoaKhoa_Click;
        dgvSinhVien.CellClick += dgvSinhVien_CellClick;
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        try
        {
            using var db = new AppDbContext();
            db.Database.CanConnect();
            LoadKhoa();
            LoadSinhVien();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể kết nối SQL Server. Hãy kiểm tra SQL Server và chạy Update-Database.\n\nChi tiết: " + ex.Message,
                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadKhoa()
    {
        using var db = new AppDbContext();
        var ds = db.Khoas.AsNoTracking().OrderBy(k => k.TenKhoa).ToList();
        cboKhoa.DataSource = null;
        cboKhoa.DisplayMember = nameof(Khoa.TenKhoa);
        cboKhoa.ValueMember = nameof(Khoa.Id);
        cboKhoa.DataSource = ds;
    }

    private void LoadSinhVien()
    {
        using var db = new AppDbContext();
        var ds = db.SinhViens
            .Include(sv => sv.Khoa)
            .AsNoTracking()
            .OrderBy(sv => sv.MaSV)
            .Select(sv => new
            {
                sv.Id,
                sv.MaSV,
                sv.HoTen,
                sv.NgaySinh,
                sv.GioiTinh,
                TenKhoa = sv.Khoa!.TenKhoa,
                sv.DiemTB
            })
            .ToList();

        dgvSinhVien.DataSource = ds;
        if (dgvSinhVien.Columns[nameof(SinhVien.Id)] != null)
            dgvSinhVien.Columns[nameof(SinhVien.Id)]!.Visible = false;

        SetHeader(nameof(SinhVien.MaSV), "Mã SV");
        SetHeader(nameof(SinhVien.HoTen), "Họ tên");
        SetHeader(nameof(SinhVien.NgaySinh), "Ngày sinh");
        SetHeader(nameof(SinhVien.GioiTinh), "Giới tính");
        SetHeader("TenKhoa", "Tên khoa");
        SetHeader(nameof(SinhVien.DiemTB), "Điểm TB");
        if (dgvSinhVien.Columns[nameof(SinhVien.NgaySinh)] != null)
            dgvSinhVien.Columns[nameof(SinhVien.NgaySinh)]!.DefaultCellStyle.Format = "dd/MM/yyyy";
    }

    private void SetHeader(string column, string header)
    {
        if (dgvSinhVien.Columns[column] != null)
            dgvSinhVien.Columns[column]!.HeaderText = header;
    }

    private bool ValidateInput(out double? diem)
    {
        diem = null;
        if (string.IsNullOrWhiteSpace(txtMaSV.Text))
        {
            MessageBox.Show("Vui lòng nhập mã sinh viên.");
            txtMaSV.Focus();
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtHoTen.Text))
        {
            MessageBox.Show("Vui lòng nhập họ tên.");
            txtHoTen.Focus();
            return false;
        }
        if (cboKhoa.SelectedValue == null || cboKhoa.SelectedValue is not int)
        {
            MessageBox.Show("Vui lòng thêm và chọn khoa trước.");
            return false;
        }
        if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
        {
            if (!double.TryParse(txtDiemTB.Text.Trim(), out var d) || d < 0 || d > 10)
            {
                MessageBox.Show("Điểm trung bình phải là số từ 0 đến 10.");
                txtDiemTB.Focus();
                return false;
            }
            diem = d;
        }
        return true;
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!ValidateInput(out var diem)) return;
            using var db = new AppDbContext();
            var ma = txtMaSV.Text.Trim();
            if (db.SinhViens.Any(sv => sv.MaSV == ma))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại.");
                return;
            }

            var sv = new SinhVien
            {
                MaSV = ma,
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                GioiTinh = rdNam.Checked ? "Nam" : "Nữ",
                DiemTB = diem,
                KhoaId = (int)cboKhoa.SelectedValue!
            };
            db.SinhViens.Add(sv);
            db.SaveChanges();
            MessageBox.Show("Thêm sinh viên thành công.");
            LoadSinhVien();
            LamMoi();
        }
        catch (Exception ex) { ShowDbError("thêm sinh viên", ex); }
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        try
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa.");
                return;
            }
            if (!ValidateInput(out var diem)) return;

            using var db = new AppDbContext();
            var ma = txtMaSV.Text.Trim();
            if (db.SinhViens.Any(sv => sv.MaSV == ma && sv.Id != selectedId))
            {
                MessageBox.Show("Mã sinh viên đã thuộc về sinh viên khác.");
                return;
            }

            var sv = db.SinhViens.FirstOrDefault(x => x.Id == selectedId);
            if (sv == null)
            {
                MessageBox.Show("Không tìm thấy sinh viên.");
                return;
            }

            sv.MaSV = ma;
            sv.HoTen = txtHoTen.Text.Trim();
            sv.NgaySinh = dtpNgaySinh.Value.Date;
            sv.GioiTinh = rdNam.Checked ? "Nam" : "Nữ";
            sv.DiemTB = diem;
            sv.KhoaId = (int)cboKhoa.SelectedValue!;
            db.SaveChanges();

            MessageBox.Show("Cập nhật sinh viên thành công.");
            LoadSinhVien();
            LamMoi();
        }
        catch (Exception ex) { ShowDbError("sửa sinh viên", ex); }
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        try
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            using var db = new AppDbContext();
            var sv = db.SinhViens.Find(selectedId);
            if (sv == null)
            {
                MessageBox.Show("Sinh viên không còn tồn tại.");
                LoadSinhVien();
                LamMoi();
                return;
            }
            db.SinhViens.Remove(sv);
            db.SaveChanges();
            MessageBox.Show("Xóa sinh viên thành công.");
            LoadSinhVien();
            LamMoi();
        }
        catch (Exception ex) { ShowDbError("xóa sinh viên", ex); }
    }

    private void btnThemKhoa_Click(object? sender, EventArgs e)
    {
        try
        {
            var ten = txtTenKhoa.Text.Trim();
            if (string.IsNullOrWhiteSpace(ten))
            {
                MessageBox.Show("Vui lòng nhập tên khoa.");
                txtTenKhoa.Focus();
                return;
            }

            using var db = new AppDbContext();
            if (db.Khoas.Any(k => k.TenKhoa.ToLower() == ten.ToLower()))
            {
                MessageBox.Show("Tên khoa đã tồn tại.");
                return;
            }
            db.Khoas.Add(new Khoa { TenKhoa = ten });
            db.SaveChanges();
            MessageBox.Show("Thêm khoa thành công.");
            txtTenKhoa.Clear();
            LoadKhoa();
        }
        catch (Exception ex) { ShowDbError("thêm khoa", ex); }
    }

    private void btnXoaKhoa_Click(object? sender, EventArgs e)
    {
        try
        {
            if (cboKhoa.SelectedValue is not int khoaId)
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa.");
                return;
            }
            using var db = new AppDbContext();
            if (db.SinhViens.Any(sv => sv.KhoaId == khoaId))
            {
                MessageBox.Show("Không thể xóa khoa vì vẫn còn sinh viên thuộc khoa này.",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var khoa = db.Khoas.Find(khoaId);
            if (khoa == null) return;
            if (MessageBox.Show("Bạn chắc chắn muốn xóa khoa này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            db.Khoas.Remove(khoa);
            db.SaveChanges();
            MessageBox.Show("Xóa khoa thành công.");
            LoadKhoa();
        }
        catch (Exception ex) { ShowDbError("xóa khoa", ex); }
    }

    private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        try
        {
            var row = dgvSinhVien.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells[nameof(SinhVien.Id)].Value);
            txtMaSV.Text = Convert.ToString(row.Cells[nameof(SinhVien.MaSV)].Value) ?? "";
            txtHoTen.Text = Convert.ToString(row.Cells[nameof(SinhVien.HoTen)].Value) ?? "";
            dtpNgaySinh.Value = Convert.ToDateTime(row.Cells[nameof(SinhVien.NgaySinh)].Value);
            var gt = Convert.ToString(row.Cells[nameof(SinhVien.GioiTinh)].Value);
            rdNam.Checked = gt == "Nam";
            rdNu.Checked = gt == "Nữ";
            txtDiemTB.Text = Convert.ToString(row.Cells[nameof(SinhVien.DiemTB)].Value) ?? "";

            var tenKhoa = Convert.ToString(row.Cells["TenKhoa"].Value);
            for (int i = 0; i < cboKhoa.Items.Count; i++)
            {
                if (cboKhoa.Items[i] is Khoa k && k.TenKhoa == tenKhoa)
                {
                    cboKhoa.SelectedIndex = i;
                    break;
                }
            }
        }
        catch (Exception ex) { ShowDbError("đọc dòng được chọn", ex); }
    }

    private void btnLamMoi_Click(object? sender, EventArgs e) => LamMoi();

    private void LamMoi()
    {
        selectedId = 0;
        txtMaSV.Clear();
        txtHoTen.Clear();
        txtDiemTB.Clear();
        txtTenKhoa.Clear();
        dtpNgaySinh.Value = DateTime.Today;
        rdNam.Checked = true;
        if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
        txtMaSV.Focus();
        dgvSinhVien.ClearSelection();
    }

    private void ShowDbError(string action, Exception ex)
    {
        MessageBox.Show($"Lỗi khi {action}.\n\nChi tiết: {ex.Message}",
            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
