
namespace UniversiteDomain.Exceptions.ParcoursExceptions;

public class InvalidNomParcoursException : Exception
{
    public InvalidNomParcoursException()
    {
    }

    public InvalidNomParcoursException(string message)
        : base(message)
    {
    }
}
