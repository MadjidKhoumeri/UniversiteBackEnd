namespace UniversiteDomain.Exceptions.NoteExceptions;

public class DuplicateNoteException : Exception
{
    public DuplicateNoteException()
    {
    }

    public DuplicateNoteException(string message)
        : base(message)
    {
    }

    public DuplicateNoteException(string message, Exception inner)
        : base(message, inner)
    {
    }
}
