using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Data;

public class AppDbContext : DbContext
{
    public DbSet<SinhVien> SinhViens => Set<SinhVien>();
    public DbSet<Khoa> Khoas => Set<Khoa>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Nếu dùng SQL Server Express, đổi Server thành .\\SQLEXPRESS
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=QuanLySinhVienDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Khoa>()
            .Property(k => k.TenKhoa)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<SinhVien>()
            .Property(sv => sv.MaSV)
            .IsRequired()
            .HasMaxLength(30);

        modelBuilder.Entity<SinhVien>()
            .HasIndex(sv => sv.MaSV)
            .IsUnique();

        modelBuilder.Entity<SinhVien>()
            .Property(sv => sv.DiemTB)
            .IsRequired(false);

        modelBuilder.Entity<SinhVien>()
            .HasOne(sv => sv.Khoa)
            .WithMany(k => k.SinhViens)
            .HasForeignKey(sv => sv.KhoaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
