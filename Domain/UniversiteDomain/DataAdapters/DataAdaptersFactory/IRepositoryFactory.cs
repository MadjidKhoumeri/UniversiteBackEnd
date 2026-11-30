namespace UniversiteDomain.DataAdapters.DataAdaptersFactory;

public interface IRepositoryFactory
{
    IParcoursRepository ParcoursRepository();

    IEtudiantRepository EtudiantRepository();

    IUeRepository UeRepository();

    INoteRepository NoteRepository();

    // Methodes de gestion de la datasource
    Task EnsureDeletedAsync();

    Task EnsureCreatedAsync();

    Task SaveChangesAsync();
}
