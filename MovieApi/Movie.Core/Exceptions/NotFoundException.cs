namespace Movie.Core.Exceptions;

// Thrown when something the client asked for does not exist -> 404
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
