using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace CodeFirst_Example.Models
{
    public class FeesContext : DbContext
    {
        public DbSet<Fees> Fees { get; set; }

        public FeesContext(DbContextOptions<FeesContext> options) : base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=HARISHKAVANA; database=gymmembu; integrated security=true; trustservercertificate=true;");
        }
    }
}