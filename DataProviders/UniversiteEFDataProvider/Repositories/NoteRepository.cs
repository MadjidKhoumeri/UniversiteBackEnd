using UniversiteDomain.Entities;
using UniversiteDomain.DataAdapters;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

public class NoteRepository(UniversiteDbContext context)
    : Repository<Note>(context), INoteRepository
{
    public async Task<Note?> FindByEtudiantAndUeAsync(
        long idEtudiant, long idUe)
    {
        return await FindAsync(idEtudiant, idUe);
    }
}
