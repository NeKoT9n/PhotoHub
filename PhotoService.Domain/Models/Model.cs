namespace PhotoHub.Domain.Models
{
    public abstract class Model
    {
        public Guid Id { get; }
        protected Model()
            => Id = Guid.NewGuid();
    }
}
