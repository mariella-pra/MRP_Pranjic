namespace MRP;

// action conflicts with existing data (e.g. username already taken). Mapped to HTTP 409.
public sealed class ConflictException: Exception
{
    public ConflictException(string message): base(message)
    {}
}