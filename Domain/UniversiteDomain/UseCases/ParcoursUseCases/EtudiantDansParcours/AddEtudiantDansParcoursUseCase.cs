using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.ParcoursExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;

public class AddEtudiantDansParcoursUseCase(
    IRepositoryFactory repositoryFactory)
{
    // Rajout d'un etudiant dans un parcours
    public async Task<Parcours> ExecuteAsync(
        Parcours parcours, Etudiant etudiant)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(etudiant);

        return await ExecuteAsync(parcours.Id, etudiant.Id);
    }

    public async Task<Parcours> ExecuteAsync(
        long idParcours, long idEtudiant)
    {
        await CheckBusinessRules(idParcours, idEtudiant);

        return await repositoryFactory.ParcoursRepository()
            .AddEtudiantAsync(idParcours, idEtudiant);
    }

    // Rajout de plusieurs etudiants dans un parcours
    public async Task<Parcours> ExecuteAsync(
        Parcours parcours, List<Etudiant> etudiants)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(etudiants);

        long[] idEtudiants = etudiants
            .Select(x => x.Id).ToArray();

        return await ExecuteAsync(parcours.Id, idEtudiants);
    }

    public async Task<Parcours> ExecuteAsync(
        long idParcours, long[] idEtudiants)
    {
        ArgumentNullException.ThrowIfNull(idEtudiants);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idParcours);
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(repositoryFactory.ParcoursRepository());

        foreach (var id in idEtudiants)
        {
            await CheckBusinessRules(idParcours, id);
        }

        return await repositoryFactory.ParcoursRepository()
            .AddEtudiantAsync(idParcours, idEtudiants);
    }

    private async Task CheckBusinessRules(
        long idParcours, long idEtudiant)
    {
        // Verification des parametres
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idParcours);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idEtudiant);

        // Verification de la factory et des repositories
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(repositoryFactory.EtudiantRepository());
        ArgumentNullException.ThrowIfNull(repositoryFactory.ParcoursRepository());

        // Recherche de l'etudiant
        List<Etudiant> etudiant =
            await repositoryFactory.EtudiantRepository()
                .FindByConditionAsync(e => e.Id.Equals(idEtudiant));

        if (etudiant is { Count: 0 })
        {
            throw new EtudiantNotFoundException(
                idEtudiant.ToString());
        }

        // Recherche du parcours
        List<Parcours> parcours =
            await repositoryFactory.ParcoursRepository()
                .FindByConditionAsync(p => p.Id.Equals(idParcours));

        if (parcours is { Count: 0 })
        {
            throw new ParcoursNotFoundException(
                idParcours.ToString());
        }

        // Verification de l'inscription
        List<Etudiant> inscrit =
            await repositoryFactory.EtudiantRepository()
                .FindByConditionAsync(
                    e => e.Id.Equals(idEtudiant)
                         && e.ParcoursSuivi != null
                         && e.ParcoursSuivi.Id.Equals(idParcours));

        if (inscrit is { Count: > 0 })
        {
            throw new DuplicateInscriptionException(
                idEtudiant + " est déjà inscrit dans le parcours : "
                + idParcours);
        }
    }
}
