using Microsoft.EntityFrameworkCore;
using mvctask1.Models;

namespace PustokClassTask.DAL
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Product> Products { get; set; }
    }
}