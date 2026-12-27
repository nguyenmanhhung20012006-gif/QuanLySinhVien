HUONG DAN CHAY PROJECT QUAN LY SINH VIEN

YEU CAU:
- Windows
- Visual Studio 2022
- Workload: .NET desktop development
- .NET 8 SDK
- SQL Server LocalDB (thuong duoc cai kem Visual Studio)

1. Giai nen QuanLySinhVien.zip.
2. Mo file QuanLySinhVien.csproj bang Visual Studio.
3. Cho NuGet restore hoan tat.
4. Mo Tools > NuGet Package Manager > Package Manager Console.
5. Chay lan luot:
   Add-Migration InitialCreate
   Update-Database
6. Chay chuong trinh bang F5.
7. Trong giao dien, nhap ten khoa moi va bam Them khoa truoc.
8. Chon khoa, nhap thong tin sinh vien va bam Them.

NEU DUNG SQL SERVER EXPRESS:
Mo Data/AppDbContext.cs va thay:
Server=(localdb)\MSSQLLocalDB
thanh:
Server=.\SQLEXPRESS

CAC CHUC NANG:
- Them, sua, xoa sinh vien
- Kiem tra trung MaSV
- Diem TB co the de trong, neu nhap phai tu 0 den 10
- Them khoa, xoa khoa co kiem tra sinh vien tham chieu
- DataGridView hien thi TenKhoa
- Tat ca thao tac CSDL co try-catch

LUU Y:
- Neu da tao migration truoc do voi model khac, khong tao migration trung ten.
- Neu loi ket noi, kiem tra LocalDB da cai va khoi dong duoc.
- Chuoi ket noi mac dinh dung SQL Server LocalDB.
