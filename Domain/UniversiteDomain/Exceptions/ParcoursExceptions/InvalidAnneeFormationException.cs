
namespace UniversiteDomain.Exceptions.ParcoursExceptions;

public class InvalidAnneeFormationException : Exception
{
    public InvalidAnneeFormationException()
    {
    }

    public InvalidAnneeFormationException(string message)
        : base(message)
    {
    }
}
