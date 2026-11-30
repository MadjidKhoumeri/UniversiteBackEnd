using UniversiteDomain.Entities;

namespace UniversiteDomain.DataAdapters;

public interface INoteRepository
{
    Task<Note?> FindByEtudiantAndUeAsync(
        long idEtudiant, long idUe);

    Task<Note> CreateAsync(Note note);
}
