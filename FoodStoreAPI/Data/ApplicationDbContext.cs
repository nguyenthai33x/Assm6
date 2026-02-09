using FoodStoreAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FoodStoreAPI.Data
{
    public class ApplicationDbContext : IdentityDbContext<NguoiDung, VaiTro, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<LoaiMon> LoaiMons { get; set; }
        public DbSet<MonAn> MonAns { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
        public DbSet<GioHang> GioHangs { get; set; }
        public DbSet<ChiTietGioHang> ChiTietGioHangs { get; set; }
        public DbSet<LichSuDatHang> LichSuDatHangs { get; set; }
        public DbSet<ThongKe> ThongKes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NguoiDung>().HasKey(u => u.MaNguoiDung);
            modelBuilder.Entity<VaiTro>().HasKey(r => r.MaVaiTro);
            modelBuilder.Entity<LoaiMon>().HasKey(l => l.MaLoai);
            modelBuilder.Entity<MonAn>().HasKey(m => m.MaMon);
            modelBuilder.Entity<HoaDon>().HasKey(h => h.MaHD);
            modelBuilder.Entity<ChiTietHoaDon>().HasKey(c => c.MaCTHD);
            modelBuilder.Entity<GioHang>().HasKey(g => g.MaGH);
            modelBuilder.Entity<ChiTietGioHang>().HasKey(c => c.MaCTGH);
            modelBuilder.Entity<LichSuDatHang>().HasKey(l => l.Id);
            modelBuilder.Entity<ThongKe>().HasKey(t => t.MaThongKe);

            modelBuilder.Entity<LichSuDatHang>()
                .HasOne(h => h.HoaDon)
                .WithMany()
                .HasForeignKey(h => h.MaHD)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
