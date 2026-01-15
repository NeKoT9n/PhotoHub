namespace PhotoHub.Domain.ValueTypes
{
    public class PathValue: ValueObject<string>
    {
        public const int MAX_LENGTH = 250;

        private PathValue(string value) : base(value) { }

        public static Result<PathValue> TryCreate(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return Result<PathValue>.Failure("Path is empty");

            path = path.Trim();

            if (path.Length > MAX_LENGTH)
                return Result<PathValue>.Failure("Path is too long");

            return Result<PathValue>.Success(new PathValue(path.Trim()));
        }

        public static PathValue Create(string path)
        {
            return new PathValue(path.Trim());
        }
    }
}
