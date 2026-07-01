using Microsoft.EntityFrameworkCore;
using WebApp_QLMAYMAC_1.Models;

namespace WebApp_QLMAYMAC_1.Data
{
    public class AppDbContext : QuanLySanXuatPhanPhoiContext
    {
        public AppDbContext() : base()
        {
        }

        public AppDbContext(DbContextOptions<QuanLySanXuatPhanPhoiContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=FV217\\SQLEXPRESSNQT;Initial Catalog=QuanLySanXuatPhanPhoi;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
            }
        }
    }
}