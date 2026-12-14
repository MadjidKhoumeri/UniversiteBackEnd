
namespace UniversiteDomain.Exceptions.ParcoursExceptions;

public class ParcoursNotFoundException : Exception
{
    public ParcoursNotFoundException()
    {
    }

    public ParcoursNotFoundException(string message)
        : base(message)
    {
    }
}
