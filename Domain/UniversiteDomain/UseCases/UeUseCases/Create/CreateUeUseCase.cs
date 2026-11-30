using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.UeExceptions;

namespace UniversiteDomain.UseCases.UeUseCases.Create;

public class CreateUeUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Ue> ExecuteAsync(
        string numeroUe, string intitule)
    {
        var ue = new Ue
        {
            NumeroUe = numeroUe,
            Intitule = intitule
        };

        return await ExecuteAsync(ue);
    }

    public async Task<Ue> ExecuteAsync(Ue ue)
    {
        await CheckBusinessRules(ue);

        Ue ueCree = await repositoryFactory.UeRepository()
            .CreateAsync(ue);

        await repositoryFactory.SaveChangesAsync();

        return ueCree;
    }

    private async Task CheckBusinessRules(Ue ue)
    {
        // Verification des parametres
        ArgumentNullException.ThrowIfNull(ue);
        ArgumentException.ThrowIfNullOrWhiteSpace(ue.NumeroUe);
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(repositoryFactory.UeRepository());

        // Verification de l'unicite du numero de l'UE
        List<Ue> existe =
            await repositoryFactory.UeRepository()
                .FindByConditionAsync(
                    u => u.NumeroUe.Equals(ue.NumeroUe));

        if (existe is { Count: > 0 })
        {
            throw new DuplicateNumeroUeException(
                ue.NumeroUe + " - Ce numero d'UE existe deja.");
        }

        // Verification de la longueur de l'intitule
        if (string.IsNullOrWhiteSpace(ue.Intitule)
            || ue.Intitule.Trim().Length <= 3)
        {
            throw new InvalidIntituleUeException(
                "L'intitule d'une UE doit contenir plus de 3 caracteres.");
        }
    }
}
