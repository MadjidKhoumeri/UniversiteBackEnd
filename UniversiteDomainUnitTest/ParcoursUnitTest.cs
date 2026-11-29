
using NUnit.Framework;
using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.ParcoursUseCases.Create;

namespace UniversiteDomainUnitTests;

public class ParcoursUnitTest
{
    [Test]
    public async Task CreateParcoursUseCase()
    {
        long id = 1;
        string nomParcours = "MIAGE";
        int anneeFormation = 1;

        Parcours parcoursSansId = new Parcours
        {
            NomParcours = nomParcours,
            AnneeFormation = anneeFormation
        };

        var mock = new Mock<IParcoursRepository>();

        var reponseFindByCondition = new List<Parcours>();

        mock.Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(reponseFindByCondition);

        Parcours parcoursCree = new Parcours
        {
            Id = id,
            NomParcours = nomParcours,
            AnneeFormation = anneeFormation
        };

        mock.Setup(repo => repo.CreateAsync(parcoursSansId))
            .ReturnsAsync(parcoursCree);

        var fauxParcoursRepository = mock.Object;

        CreateParcoursUseCase useCase =
            new CreateParcoursUseCase(fauxParcoursRepository);

        var parcoursTeste =
            await useCase.ExecuteAsync(parcoursSansId);

        Assert.That(parcoursTeste.Id,
            Is.EqualTo(parcoursCree.Id));

        Assert.That(parcoursTeste.NomParcours,
            Is.EqualTo(parcoursCree.NomParcours));

        Assert.That(parcoursTeste.AnneeFormation,
            Is.EqualTo(parcoursCree.AnneeFormation));
    }
}
