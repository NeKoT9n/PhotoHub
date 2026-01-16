using PhotoService.Domain.ValueTypes.Validation;

namespace PhotoService.Domain.ValueTypes;

public class GuidId
{
    public Guid Value { get; }
        
    private GuidId(Guid value)
    {
        Value = value;
    }

    public static Result<GuidId, Error> TryCreate(Guid id)
    {
        if (id.Equals(Guid.Empty))
            return Errors.General.ValueIsInvalid(nameof(id));
        
        return Create(id);
    }

    public static GuidId Create(Guid id)
    {
        return new GuidId(id);
    }
    
    public static GuidId Create()
    {
        return new GuidId(Guid.NewGuid());
    }
}