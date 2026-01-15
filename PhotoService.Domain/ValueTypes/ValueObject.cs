namespace PhotoHub.Domain.ValueTypes
{
    public class ValueObject<T> : IEquatable<ValueObject<T>>
    {
        public T Value {  get; private set; } 

        protected ValueObject(T value)
        {
            Value = value;
        }

        public bool Equals(ValueObject<T>? obj)
        {
            if (obj is not ValueObject<T> other)
                return false;

            return EqualityComparer<T>.Default.Equals(Value, other.Value);
        }

        public override int GetHashCode()
        {
            return EqualityComparer<T>.Default.GetHashCode(Value!);
        }
    }
}
