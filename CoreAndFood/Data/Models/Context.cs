
using Microsoft.EntityFrameworkCore;

namespace CoreAndFood.Data.Models
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options): base(options) //bu kısımda veri tabının ijection yapabilmesi dbcontext sınfıfından options üretimesi gerkişyor
        {
        }

        public DbSet<Category> Categories {get; set;}
        public DbSet<Food> Foods {get; set;}
        public DbSet<Admin> Admins {get; set;}  
    }
}
