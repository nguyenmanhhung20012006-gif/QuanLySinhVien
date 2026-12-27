namespace QuanLySinhVien.Models;

public class Khoa
{
    public int Id { get; set; }
    public string TenKhoa { get; set; } = string.Empty;
    public ICollection<SinhVien> SinhViens { get; set; } = new List<SinhVien>();
}
