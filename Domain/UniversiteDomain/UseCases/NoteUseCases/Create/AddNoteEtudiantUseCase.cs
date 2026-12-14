using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteDomain.Exceptions.NoteExceptions;

namespace UniversiteDomain.UseCases.NoteUseCases.Create;

public class AddNoteEtudiantUseCase(
    IRepositoryFactory repositoryFactory)
{
    public async Task<Note> ExecuteAsync(
        Etudiant etudiant, Ue ue, float valeur)
    {
        ArgumentNullException.ThrowIfNull(etudiant);
        ArgumentNullException.ThrowIfNull(ue);

        return await ExecuteAsync(
            etudiant.Id, ue.Id, valeur);
    }

    public async Task<Note> ExecuteAsync(
        long idEtudiant, long idUe, float valeur)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idEtudiant);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idUe);

        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(
            repositoryFactory.EtudiantRepository());
        ArgumentNullException.ThrowIfNull(
            repositoryFactory.UeRepository());
        ArgumentNullException.ThrowIfNull(
            repositoryFactory.NoteRepository());

        if (float.IsNaN(valeur) || valeur < 0 || valeur > 20)
        {
            throw new InvalidNoteException(
                "La note doit etre comprise entre 0 et 20.");
        }

        List<Etudiant> etudiants =
            await repositoryFactory.EtudiantRepository()
                .FindByConditionAsync(
                    e => e.Id.Equals(idEtudiant));

        if (etudiants == null || etudiants.Count == 0)
        {
            throw new EtudiantNotFoundException(
                idEtudiant.ToString());
        }

        Etudiant etudiant = etudiants[0];

        List<Ue> ues =
            await repositoryFactory.UeRepository()
                .FindByConditionAsync(
                    u => u.Id.Equals(idUe));

        if (ues == null || ues.Count == 0)
        {
            throw new UeNotFoundException(
                idUe.ToString());
        }

        Ue ue = ues[0];

        if (etudiant.ParcoursSuivi?.UesEnseignees?
                .Any(u => u.Id.Equals(idUe)) != true)
        {
            throw new UeHorsParcoursException(
                "Cette UE n'appartient pas au parcours de l'etudiant.");
        }

        Note? noteExistante =
            await repositoryFactory.NoteRepository()
                .FindByEtudiantAndUeAsync(idEtudiant, idUe);

        if (noteExistante != null)
        {
            throw new DuplicateNoteException(
                "Cet etudiant possede deja une note dans cette UE.");
        }

        Note note = new Note
        {
            EtudiantId = etudiant.Id,
            UeId = ue.Id,
            Valeur = valeur,
            Etudiant = etudiant,
            Ue = ue
        };

        Note noteCreee =
            await repositoryFactory.NoteRepository()
                .CreateAsync(note);

        await repositoryFactory.SaveChangesAsync();

        return noteCreee;
    }
}
