using PhotoHub.Domain.ValueTypes;

namespace PhotoHub.Domain.Models
{
    public class Photo(PathValue path) : Model()
    {
        public PathValue Path { get; private set; } = path;

        public static Result<Photo> Create(PathValue path)
        {
            return Result<Photo>.Success(new Photo(path));
        }
    }
}
