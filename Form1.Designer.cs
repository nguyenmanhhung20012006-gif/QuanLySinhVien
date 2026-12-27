namespace QuanLySinhVien;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblMaSV = null!;
    private Label lblHoTen = null!;
    private Label lblNgaySinh = null!;
    private Label lblGioiTinh = null!;
    private Label lblKhoa = null!;
    private Label lblDiemTB = null!;
    private Label lblTenKhoa = null!;
    private TextBox txtMaSV = null!;
    private TextBox txtHoTen = null!;
    private TextBox txtDiemTB = null!;
    private TextBox txtTenKhoa = null!;
    private DateTimePicker dtpNgaySinh = null!;
    private RadioButton rdNam = null!;
    private RadioButton rdNu = null!;
    private ComboBox cboKhoa = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnLamMoi = null!;
    private Button btnThemKhoa = null!;
    private Button btnXoaKhoa = null!;
    private DataGridView dgvSinhVien = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblMaSV = new Label();
        lblHoTen = new Label();
        lblNgaySinh = new Label();
        lblGioiTinh = new Label();
        lblKhoa = new Label();
        lblDiemTB = new Label();
        lblTenKhoa = new Label();
        txtMaSV = new TextBox();
        txtHoTen = new TextBox();
        txtDiemTB = new TextBox();
        txtTenKhoa = new TextBox();
        dtpNgaySinh = new DateTimePicker();
        rdNam = new RadioButton();
        rdNu = new RadioButton();
        cboKhoa = new ComboBox();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnLamMoi = new Button();
        btnThemKhoa = new Button();
        btnXoaKhoa = new Button();
        dgvSinhVien = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
        SuspendLayout();

        lblTitle.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
        lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(28, 75, 130);
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Location = new Point(12, 12);
        lblTitle.Size = new Size(1060, 42);

        int lx = 24, tx = 145, w = 245, h = 28, y = 85, step = 48;
        SetupLabel(lblMaSV, "Mã sinh viên", lx, y);
        SetupText(txtMaSV, tx, y, w);
        y += step;
        SetupLabel(lblHoTen, "Họ tên", lx, y);
        SetupText(txtHoTen, tx, y, w);
        y += step;
        SetupLabel(lblNgaySinh, "Ngày sinh", lx, y);
        dtpNgaySinh.Location = new Point(tx, y);
        dtpNgaySinh.Size = new Size(w, h);
        dtpNgaySinh.Format = DateTimePickerFormat.Short;
        y += step;
        SetupLabel(lblGioiTinh, "Giới tính", lx, y);
        rdNam.Text = "Nam";
        rdNam.Location = new Point(tx, y + 3);
        rdNam.AutoSize = true;
        rdNu.Text = "Nữ";
        rdNu.Location = new Point(tx + 95, y + 3);
        rdNu.AutoSize = true;
        y += step;
        SetupLabel(lblKhoa, "Khoa", lx, y);
        cboKhoa.Location = new Point(tx, y);
        cboKhoa.Size = new Size(w, h);
        cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
        y += step;
        SetupLabel(lblDiemTB, "Điểm trung bình", lx, y);
        SetupText(txtDiemTB, tx, y, w);

        btnThem.Text = "Thêm";
        btnThem.Location = new Point(24, 385);
        btnThem.Size = new Size(105, 36);
        btnThem.BackColor = Color.FromArgb(30, 145, 85);
        btnThem.ForeColor = Color.White;
        btnThem.FlatStyle = FlatStyle.Flat;

        btnSua.Text = "Sửa";
        btnSua.Location = new Point(140, 385);
        btnSua.Size = new Size(105, 36);
        btnSua.BackColor = Color.FromArgb(35, 105, 190);
        btnSua.ForeColor = Color.White;
        btnSua.FlatStyle = FlatStyle.Flat;

        btnXoa.Text = "Xóa";
        btnXoa.Location = new Point(24, 430);
        btnXoa.Size = new Size(105, 36);
        btnXoa.BackColor = Color.FromArgb(195, 55, 55);
        btnXoa.ForeColor = Color.White;
        btnXoa.FlatStyle = FlatStyle.Flat;

        btnLamMoi.Text = "Làm mới";
        btnLamMoi.Location = new Point(140, 430);
        btnLamMoi.Size = new Size(105, 36);

        lblTenKhoa.Text = "Tên khoa mới";
        lblTenKhoa.Location = new Point(24, 495);
        lblTenKhoa.Size = new Size(115, 25);
        SetupText(txtTenKhoa, tx, 492, w);
        btnThemKhoa.Text = "Thêm khoa";
        btnThemKhoa.Location = new Point(tx, 530);
        btnThemKhoa.Size = new Size(115, 34);
        btnXoaKhoa.Text = "Xóa khoa đang chọn";
        btnXoaKhoa.Location = new Point(tx + 125, 530);
        btnXoaKhoa.Size = new Size(145, 34);

        dgvSinhVien.Location = new Point(425, 78);
        dgvSinhVien.Size = new Size(640, 485);
        dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSinhVien.BackgroundColor = Color.White;
        dgvSinhVien.BorderStyle = BorderStyle.Fixed3D;
        dgvSinhVien.ReadOnly = true;
        dgvSinhVien.AllowUserToAddRows = false;
        dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSinhVien.MultiSelect = false;
        dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        Controls.AddRange(new Control[] {
            lblTitle, lblMaSV, lblHoTen, lblNgaySinh, lblGioiTinh, lblKhoa, lblDiemTB,
            lblTenKhoa, txtMaSV, txtHoTen, txtDiemTB, txtTenKhoa, dtpNgaySinh,
            rdNam, rdNu, cboKhoa, btnThem, btnSua, btnXoa, btnLamMoi,
            btnThemKhoa, btnXoaKhoa, dgvSinhVien
        });

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1085, 590);
        MinimumSize = new Size(950, 550);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý sinh viên";
        ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private static void SetupLabel(Label label, string text, int x, int y)
    {
        label.Text = text;
        label.Location = new Point(x, y + 4);
        label.Size = new Size(115, 25);
    }

    private static void SetupText(TextBox box, int x, int y, int width)
    {
        box.Location = new Point(x, y);
        box.Size = new Size(width, 28);
    }
}
