using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.ParcoursExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.Create;

public class CreateParcoursUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Parcours> ExecuteAsync(Parcours parcours)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(repositoryFactory.ParcoursRepository());

        if (string.IsNullOrWhiteSpace(parcours.NomParcours))
        {
            throw new InvalidNomParcoursException(
                "Le nom du parcours est obligatoire.");
        }

        if (parcours.AnneeFormation <= 0)
        {
            throw new InvalidAnneeFormationException(
                "L'année de formation doit être positive.");
        }

        var parcoursExistants =
            await repositoryFactory.ParcoursRepository()
                .FindByConditionAsync(
                    p => p.NomParcours == parcours.NomParcours
                         && p.AnneeFormation == parcours.AnneeFormation);

        if (parcoursExistants.Any())
        {
            throw new DuplicateParcoursException(
                "Ce parcours existe déjà.");
        }

        var parcoursCree =
            await repositoryFactory.ParcoursRepository()
                .CreateAsync(parcours);

        await repositoryFactory.SaveChangesAsync();

        return parcoursCree;
    }
}
