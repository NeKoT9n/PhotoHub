namespace PhotoService.Domain.ValueTypes.Validation;

public record Error
{
    public const string SEPARATOR = "|";
    public string Code { get; }
    public string Message { get; }
    
    private Error(string code, string message)
    {
        Code = code;
        Message = message;
    }

    public static Error Create(string code, string message)
        => new Error(code, message);

    public string Serialize()
    {
        return string.Join(SEPARATOR, Code, Message);
    }
    
    public static Error Deserialize(string serialized)
    {
        var codeMessage = serialized.Split(SEPARATOR);
        
        return codeMessage.Length < 2 ? 
            throw new ArgumentException($"{nameof(serialized)} is invalid")
            : new Error(codeMessage[0], codeMessage[1]);
    }
}

public static class Errors
{
    public static class General
    {
        public static Error ValueIsInvalid(string? name = null)
        {
            var label = name ?? "value";
            return Error.Create("value.is.invalid", $"{label} is invalid");
        }
        
        public static Error NotFound(Guid? id = null)
        {
            var forId = id == null ? "" : $"for id: {id.Value}";
            return Error.Create("record.not.found", $"Record not found {forId}");
        }
    }
}