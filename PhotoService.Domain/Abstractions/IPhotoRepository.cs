using PhotoService.Domain.Models;

namespace PhotoService.Domain.Abstractions;

public interface IPhotoRepository
{
    public Task<IReadOnlyCollection<Photo>> GetAll();
    public Task Add(Photo photo);
    Task<IReadOnlyCollection<Photo>> GetAllByProfileId(Guid profileId);
}