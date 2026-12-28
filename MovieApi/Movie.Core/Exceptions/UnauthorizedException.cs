namespace Movie.Core.Exceptions;

// Thrown when the login details are wrong -> 401
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}
