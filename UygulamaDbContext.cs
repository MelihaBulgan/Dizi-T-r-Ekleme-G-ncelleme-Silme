using Microsoft.EntityFrameworkCore;
using ödevdiziekle.Models;

namespace ödevdiziekle.Utility
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options) { }
    
        public DbSet<DiziTuru> DiziTurleri { get; set; }
    }
}
