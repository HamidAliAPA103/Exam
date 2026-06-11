using Adventure.Models;
using Adventure.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace Adventure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }
        public DbSet<People> Peoples { get; set; }


    }
}
