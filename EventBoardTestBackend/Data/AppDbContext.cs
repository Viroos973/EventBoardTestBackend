using EventBoardTestBackend.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EventBoardTestBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Token> Tokens { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyManager> CompanyManagers { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventRegistration> EventsRegistrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserRole>().HasKey(e => new { e.UserId, e.RoleId });
            modelBuilder.Entity<CompanyManager>().HasKey(cm => cm.UserId);
            modelBuilder.Entity<EventRegistration>().HasKey(e => new { e.StudentId, e.EventId });

            modelBuilder.Entity<CompanyManager>()
                .HasOne(cm => cm.User)
                .WithOne(u => u.CompanyManager)
                .HasForeignKey<CompanyManager>(cm => cm.UserId);

            modelBuilder.Entity<CompanyManager>()
                .HasOne(cm => cm.Company)
                .WithMany(c => c.Manager)
                .HasForeignKey(cm => cm.CompanyId);
        }
    }
}
