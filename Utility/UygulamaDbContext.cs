using Microsoft.EntityFrameworkCore;
namespace WebApp1.Utility
{
    public class UygulamaDbContext : DbContext
    {
       public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) :base(options) { }
        

    }
}
