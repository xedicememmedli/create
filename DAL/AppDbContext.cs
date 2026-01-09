using front_to_back_code.Controllers;
using front_to_back_code.Models;
using Microsoft.EntityFrameworkCore;

namespace front_to_back_code.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}

