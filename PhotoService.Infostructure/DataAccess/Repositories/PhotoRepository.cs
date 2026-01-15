using Microsoft.EntityFrameworkCore;
using PhotoHub.Domain.Models;
using PhotoService.Infostructure.Mappers;

namespace PhotoService.Infostructure.DataAccess.Repositories
{
    public class PhotoRepository(PhotoDbContext photoDbContext)
    {
        private readonly PhotoDbContext _context = photoDbContext;

        public async Task<IReadOnlyCollection<Photo>> GetAll()
        {
            var entities = await _context.Photos
                .AsNoTracking()
                .ToListAsync();

            return entities
                .Select(PhotoMapper.ToDomain)
                .ToList();
        }

        public async Task Add(Photo photo)
        {
            var entity = PhotoMapper.ToEntity(photo);

            await _context.Photos.AddAsync(entity);
            await SaveChanges();
        }

        private async Task SaveChanges()
           => await _context.SaveChangesAsync();
    }
}
