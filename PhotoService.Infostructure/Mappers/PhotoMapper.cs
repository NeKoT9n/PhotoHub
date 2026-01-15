using PhotoHub.Domain.Models;
using PhotoHub.Domain.ValueTypes;
using PhotoService.Infostructure.DataAccess.Entities;

namespace PhotoService.Infostructure.Mappers
{
    public static class PhotoMapper
    {
        public static Photo ToDomain(PhotoEntity entity)
        {
            return new Photo(
                PathValue.Create(entity.Path)
                );
        }

        public static PhotoEntity ToEntity(Photo model)
        {
            return new PhotoEntity()
            {
                Id = model.Id,
                Path = model.Path.Value,
            };
        }
    }
}
