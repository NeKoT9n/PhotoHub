using Microsoft.EntityFrameworkCore;
using PhotoService.Domain.Abstractions;
using PhotoService.Domain.Models;
using PhotoService.Infostructure.Mappers;

namespace PhotoService.Infostructure.DataAccess.Repositories
{
    public class PhotoRepository(PhotoDbContext photoDbContext) : IPhotoRepository
    {
        public async Task<IReadOnlyCollection<Photo>> GetAll()
        {
            var entities = await photoDbContext.Photos
                .AsNoTracking()
                .ToListAsync();

            return entities
                .Select(PhotoMapper.ToDomain)
                .ToList();
        }

        public async Task Add(Photo photo)
        {
            var entity = PhotoMapper.ToEntity(photo);

            await photoDbContext.Photos.AddAsync(entity);
            await SaveChanges();
        }
        
        public async Task<IReadOnlyCollection<Photo>> GetAllByProfileId(Guid profileId)
        {
            var photos = await photoDbContext.Photos 
                .AsNoTracking()
                .Where(p => p.ProfileId == profileId)
                .ToListAsync();

            return photos.Select(PhotoMapper.ToDomain).ToList();
        }

        private async Task SaveChanges()
            => await photoDbContext.SaveChangesAsync();
    }
}