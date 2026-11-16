using Microsoft.EntityFrameworkCore;
using WebApp1.Models;
namespace WebApp1.Utility
{
    public class UygulamaDbContext : DbContext
    {
       public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) :base(options) { }
        
       public DbSet<KitapTuru> KitapTurleri { get; set; }



    }
}
