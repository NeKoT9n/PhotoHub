using PhotoService.Application.Photos.Requests;
using PhotoService.Domain.Models;

namespace PhotoService.Application.Abstractions;

public interface IPhotoService
{
    Task<IReadOnlyCollection<Photo>> GetAll();
    Task Create(CreatePhotoRequest request);
    Task<IReadOnlyCollection<Photo>> GetByProfileId(Guid profileId);
}