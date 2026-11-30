namespace UniversiteDomain.Exceptions.NoteExceptions;

public class UeHorsParcoursException : Exception
{
    public UeHorsParcoursException()
    {
    }

    public UeHorsParcoursException(string message)
        : base(message)
    {
    }

    public UeHorsParcoursException(string message, Exception inner)
        : base(message, inner)
    {
    }
}
