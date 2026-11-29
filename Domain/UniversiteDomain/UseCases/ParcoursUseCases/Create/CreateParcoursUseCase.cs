
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.ParcoursExceptions;

namespace UniversiteDomain.UseCases.ParcoursUseCases.Create;

public class CreateParcoursUseCase
{
    private readonly IParcoursRepository _parcoursRepository;

    public CreateParcoursUseCase(IParcoursRepository parcoursRepository)
    {
        _parcoursRepository = parcoursRepository;
    }

    public async Task<Parcours> ExecuteAsync(Parcours parcours)
    {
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
            await _parcoursRepository.FindByConditionAsync(
                p => p.NomParcours == parcours.NomParcours
                     && p.AnneeFormation == parcours.AnneeFormation);

        if (parcoursExistants.Any())
        {
            throw new DuplicateParcoursException(
                "Ce parcours existe déjà.");
        }

        var parcoursCree =
            await _parcoursRepository.CreateAsync(parcours);

        await _parcoursRepository.SaveChangesAsync();

        return parcoursCree;
    }
}
