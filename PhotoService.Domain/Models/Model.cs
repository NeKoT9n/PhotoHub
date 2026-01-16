namespace PhotoService.Domain.Models
{
    public abstract class Model<T>(T id)
    {
        public T Id { get; } = id;
    }
}
