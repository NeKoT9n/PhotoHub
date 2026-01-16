
using PhotoService.Domain.ValueTypes.Validation;

namespace PhotoService.Domain.ValueTypes
{
    public class PhotoPath
    {
        public const int MAX_LENGTH = 250;
        
        public string Value { get; }

        private PhotoPath(string value)
        {
            Value = value;
        }

        public static Result<PhotoPath, Error> TryCreate(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return Errors.General.ValueIsInvalid(nameof(path));
            
            if (path.Length > MAX_LENGTH)
                return Errors.General.ValueIsInvalid(nameof(path));

            return Create(path);
        }

        public static PhotoPath Create(string path)
        {
            return new PhotoPath(path.Trim());
        }
    }
}
