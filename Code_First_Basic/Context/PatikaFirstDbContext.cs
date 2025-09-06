using Code_First_Basic.Entity;
using Microsoft.EntityFrameworkCore;

namespace Code_First_Basic.Context
{
    public class PatikaFirstDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB; 
                database=PatikaCodeFirstDb1; Trusted_Connection=true; TrustServerCertificate=true");
            base.OnConfiguring(optionsBuilder);
        }
        public DbSet<MovieEntity> Movies => Set<MovieEntity>();
        public DbSet<GameEntity> Games => Set<GameEntity>();
    }
}
