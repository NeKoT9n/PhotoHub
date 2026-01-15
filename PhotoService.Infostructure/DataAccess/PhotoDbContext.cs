using Microsoft.EntityFrameworkCore;
using PhotoService.Infostructure.DataAccess.Entities;

namespace PhotoService.Infostructure.DataAccess
{
    public class PhotoDbContext(DbContextOptions<PhotoDbContext> options) 
        : DbContext(options)
    {
        public DbSet<PhotoEntity> Photos => Set<PhotoEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PhotoDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
