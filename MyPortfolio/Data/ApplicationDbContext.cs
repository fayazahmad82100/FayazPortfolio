using Microsoft.EntityFrameworkCore;
using MyPortfolio.Models;
using System.Security.Cryptography.X509Certificates;

namespace MyPortfolio.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {   
        }

        public DbSet<ContactMessage> ContactMessages { get; set; }

    }
}
