using Microsoft.EntityFrameworkCore;


namespace WebApp_QLMAYMAC_1.Data
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=FV217\\SQLEXPRESSNQT;Initial Catalog=QuanLySanXuatPhanPhoi;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
            }
        }



    }
}
