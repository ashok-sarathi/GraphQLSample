using GraphQLSample.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLSample.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<Contact>()
                .HasKey(x => x.Id);

            modelBuilder.Entity<Contact>()
                .Property(x => x.Name)
                .IsRequired();

            modelBuilder.Entity<Contact>()
                .Property(x => x.Email)
                .IsRequired();

            modelBuilder.Entity<Contact>()
                .Property(x => x.Phone)
                .IsRequired();
        }
    }
}
