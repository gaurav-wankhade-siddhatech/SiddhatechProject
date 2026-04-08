
using Microsoft.EntityFrameworkCore;
using siddhatechproject.Entity;

namespace siddhatechproject.Respository
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }
           
        public DbSet<BankAccount> BankAccounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<BankAccount>()
                .Property(b => b.balance)
                .HasPrecision(18, 4); 
        }

    }
}
