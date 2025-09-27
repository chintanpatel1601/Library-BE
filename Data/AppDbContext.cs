
using Microsoft.EntityFrameworkCore;
using OnlineLibrary.Api.Models;

namespace OnlineLibrary.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<BorrowTransaction> BorrowTransactions => Set<BorrowTransaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(e =>
            {
                e.HasKey(x => x.UserId);
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.Role).HasMaxLength(20).IsRequired();
            });

            modelBuilder.Entity<Book>(e =>
            {
                e.HasKey(x => x.BookId);
            });

            modelBuilder.Entity<BorrowTransaction>(e =>
            {
                e.HasKey(x => x.TransactionId);
                e.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne<Book>().WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Cascade);
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            });
        }
    }
}
