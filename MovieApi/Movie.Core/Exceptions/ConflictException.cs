namespace Movie.Core.Exceptions;

// Thrown when the request collides with data that already exists -> 409
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
