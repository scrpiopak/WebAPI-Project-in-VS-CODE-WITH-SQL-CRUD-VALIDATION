using Microsoft.EntityFrameworkCore;
using EnterpriseERP.APISQL.Models;

namespace EnterpriseERP.APISQL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}