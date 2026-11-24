using Gym01.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Gym01.Contexts
{
    public class GymDbContext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymDb;Trusted_Connection=True;TrustServerCertificate=true;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder) // fluent API configurations
        {
           modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        #region DbSets
        public DbSet<Trainer> Trainers { get; set; } = default!;
        public DbSet<Member> Members { get; set; } = default!;
        public DbSet<Plan> Plans { get; set; } = default!;
        public DbSet<Membership> Memberships { get; set; } = default!;

        public DbSet<Session> Sessions { get; set; } = default!;
        #endregion

    }
}
