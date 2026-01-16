using PhotoService.Domain.Models;
using PhotoService.Domain.ValueTypes;
using PhotoService.Infostructure.DataAccess.Entities;

namespace PhotoService.Infostructure.Mappers
{
    public static class PhotoMapper
    {
        public static Photo ToDomain(PhotoEntity entity)
        {
            return new Photo(
                GuidId.Create(entity.Id),
                PhotoPath.Create(entity.Path),
                GuidId.Create(entity.ProfileId)
                );
        }

        public static PhotoEntity ToEntity(Photo model)
        {
            return new PhotoEntity()
            {
                Id = model.Id.Value,
                ProfileId = model.ProfileId.Value,
                Path = model.PhotoPath.Value,
            };
        }
    }
}
