namespace UniversiteDomain.Exceptions.EtudiantExceptions;

public class EtudiantNotFoundException : Exception
{
    public EtudiantNotFoundException()
    {
    }

    public EtudiantNotFoundException(string message)
        : base(message)
    {
    }
}
