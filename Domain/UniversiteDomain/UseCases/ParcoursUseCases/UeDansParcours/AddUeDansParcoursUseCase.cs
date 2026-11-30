using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.ParcoursExceptions;
using UniversiteDomain.Exceptions.UeExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;

public class AddUeDansParcoursUseCase(
    IRepositoryFactory repositoryFactory)
{
    // Rajout d'une UE dans un parcours
    public async Task<Parcours> ExecuteAsync(
        Parcours parcours, Ue ue)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(ue);

        return await ExecuteAsync(parcours.Id, ue.Id);
    }

    public async Task<Parcours> ExecuteAsync(
        long idParcours, long idUe)
    {
        await CheckBusinessRules(idParcours, idUe);

        return await repositoryFactory.ParcoursRepository()
            .AddUeAsync(idParcours, idUe);
    }

    // Rajout de plusieurs UEs dans un parcours
    public async Task<Parcours> ExecuteAsync(
        Parcours parcours, List<Ue> ues)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(ues);

        long[] idUes = ues.Select(x => x.Id).ToArray();

        return await ExecuteAsync(parcours.Id, idUes);
    }

    public async Task<Parcours> ExecuteAsync(
        long idParcours, long[] idUes)
    {
        ArgumentNullException.ThrowIfNull(idUes);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idParcours);
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(
            repositoryFactory.ParcoursRepository());

        if (idUes.Length == 0)
        {
            throw new ArgumentException(
                "La liste des UEs ne doit pas etre vide.");
        }

        // Verification des doublons dans la liste
        if (idUes.Distinct().Count() != idUes.Length)
        {
            throw new DuplicateUeDansParcoursException(
                "La liste contient plusieurs fois la meme UE.");
        }

        // Verification de toutes les regles avant modification
        foreach (var id in idUes)
        {
            await CheckBusinessRules(idParcours, id);
        }

        return await repositoryFactory.ParcoursRepository()
            .AddUeAsync(idParcours, idUes);
    }

    private async Task CheckBusinessRules(
        long idParcours, long idUe)
    {
        // Verification des parametres
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idParcours);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idUe);

        // Verification des repositories
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(
            repositoryFactory.UeRepository());
        ArgumentNullException.ThrowIfNull(
            repositoryFactory.ParcoursRepository());

        // Recherche de l'UE
        List<Ue> ue =
            await repositoryFactory.UeRepository()
                .FindByConditionAsync(
                    e => e.Id.Equals(idUe));

        if (ue == null || ue.Count == 0)
        {
            throw new UeNotFoundException(
                idUe.ToString());
        }

        // Recherche du parcours
        List<Parcours> parcours =
            await repositoryFactory.ParcoursRepository()
                .FindByConditionAsync(
                    p => p.Id.Equals(idParcours));

        if (parcours == null || parcours.Count == 0)
        {
            throw new ParcoursNotFoundException(
                idParcours.ToString());
        }

        // Verification que l'UE n'est pas deja presente
        if (parcours[0].UesEnseignees?.Any(
                e => e.Id.Equals(idUe)) == true)
        {
            throw new DuplicateUeDansParcoursException(
                idUe + " est deja presente dans le parcours : "
                + idParcours);
        }
    }
}
