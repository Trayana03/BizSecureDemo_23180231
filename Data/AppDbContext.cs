
        using Microsoft.EntityFrameworkCore;
        using BizSecureDemo_23180231.Models;
        namespace BizSecureDemo_23180231.Data;
    public class AppDbContext : DbContext
    {
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<Order> Orders => Set<Order>();
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }

