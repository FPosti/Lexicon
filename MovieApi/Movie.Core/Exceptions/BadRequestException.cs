namespace Movie.Core.Exceptions;

// Thrown when the request breaks a rule (bad id, business rule...) -> 400
public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message)
    {
    }
}
