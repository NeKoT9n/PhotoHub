
namespace PhotoService.Infostructure.DataAccess.Entities
{
    public class PhotoEntity : Entity
    {
        public Guid ProfileId { get; set; }
        public string Path { get; set; } = string.Empty;
    }
}
