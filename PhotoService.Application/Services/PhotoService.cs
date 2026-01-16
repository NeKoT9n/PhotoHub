using PhotoService.Application.Abstractions;
using PhotoService.Application.Photos.Requests;
using PhotoService.Domain.Abstractions;
using PhotoService.Domain.Models;
using PhotoService.Domain.ValueTypes;

namespace PhotoService.Application.Services;

public class PhotoService(IPhotoRepository repository) : IPhotoService
{
    public async Task<IReadOnlyCollection<Photo>> GetAll()
        => await repository.GetAll();

    public async Task<IReadOnlyCollection<Photo>> GetByProfileId(Guid profileId)
        => await repository.GetAllByProfileId(profileId);
    
    public async Task Create(CreatePhotoRequest command)
    {
        var path = PhotoPath.TryCreate("12312").Value;
        var profileId = GuidId.Create(command.ProfileId);

        var photo = Photo.Create(path, profileId);
        
        await repository.Add(photo);
    }
    
}