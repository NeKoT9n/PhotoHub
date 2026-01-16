using PhotoService.Domain.ValueTypes;
using PhotoService.Domain.ValueTypes.Validation;

namespace PhotoService.Domain.Models
{
    public class Photo(GuidId id, PhotoPath photoPath, GuidId profileId) : Model<GuidId>(id)
    {
        public GuidId ProfileId { get; private set; } = profileId;
        public PhotoPath PhotoPath { get; private set; } = photoPath;

        public static Photo Create(PhotoPath photoPath, GuidId guidId)
        {
            var id = GuidId.Create();
            return new Photo(id, photoPath,  guidId);
        }
    }
}
