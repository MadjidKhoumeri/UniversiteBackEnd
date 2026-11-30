using NUnit.Framework;
using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.ParcoursExceptions;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteDomain.UseCases.ParcoursUseCases.UeDansParcours;

namespace UniversiteDomainUnitTests;

public class AddUeDansParcoursUnitTest
{
    private Mock<IUeRepository> mockUe = null!;
    private Mock<IParcoursRepository> mockParcours = null!;
    private Mock<IRepositoryFactory> mockFactory = null!;

    private Ue ue = null!;
    private Parcours parcours = null!;

    [SetUp]
    public void Setup()
    {
        ue = new Ue
        {
            Id = 1,
            NumeroUe = "UE01",
            Intitule = "Ingenierie logicielle"
        };

        parcours = new Parcours
        {
            Id = 3,
            NomParcours = "MIAGE",
            AnneeFormation = 1,
            UesEnseignees = new List<Ue>()
        };

        mockUe = new Mock<IUeRepository>();
        mockParcours = new Mock<IParcoursRepository>();
        mockFactory = new Mock<IRepositoryFactory>();

        List<Ue> ues = new List<Ue> { ue };

        List<Parcours> parcoursExistants =
            new List<Parcours> { parcours };

        mockUe
            .Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(
                (Expression<Func<Ue, bool>> condition) =>
                    ues.Where(condition.Compile()).ToList());

        mockParcours
            .Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(
                (Expression<Func<Parcours, bool>> condition) =>
                    parcoursExistants
                        .Where(condition.Compile()).ToList());

        mockFactory
            .Setup(factory => factory.UeRepository())
            .Returns(mockUe.Object);

        mockFactory
            .Setup(factory => factory.ParcoursRepository())
            .Returns(mockParcours.Object);
    }

    [Test]
    public async Task AddUeDansParcoursUseCase()
    {
        Parcours parcoursFinal = new Parcours
        {
            Id = parcours.Id,
            NomParcours = parcours.NomParcours,
            AnneeFormation = parcours.AnneeFormation,
            UesEnseignees = new List<Ue> { ue }
        };

        mockParcours
            .Setup(repo => repo.AddUeAsync(
                parcours.Id, ue.Id))
            .ReturnsAsync(parcoursFinal);

        var useCase =
            new AddUeDansParcoursUseCase(mockFactory.Object);

        var resultat =
            await useCase.ExecuteAsync(parcours.Id, ue.Id);

        Assert.That(resultat.Id, Is.EqualTo(parcours.Id));

        Assert.That(resultat.UesEnseignees, Is.Not.Null);

        Assert.That(resultat.UesEnseignees!.Count,
            Is.EqualTo(1));

        Assert.That(resultat.UesEnseignees[0].Id,
            Is.EqualTo(ue.Id));

        mockParcours.Verify(
            repo => repo.AddUeAsync(parcours.Id, ue.Id),
            Times.Once);
    }

    [Test]
    public void AddUeDejaPresenteDansParcours()
    {
        parcours.UesEnseignees!.Add(ue);

        var useCase =
            new AddUeDansParcoursUseCase(mockFactory.Object);

        Assert.ThrowsAsync<DuplicateUeDansParcoursException>(
            async () =>
                await useCase.ExecuteAsync(parcours.Id, ue.Id));

        mockParcours.Verify(
            repo => repo.AddUeAsync(
                It.IsAny<long>(), It.IsAny<long>()),
            Times.Never);
    }

    [Test]
    public void AddUeInexistanteDansParcours()
    {
        long idUeInexistante = 999;

        var useCase =
            new AddUeDansParcoursUseCase(mockFactory.Object);

        Assert.ThrowsAsync<UeNotFoundException>(
            async () =>
                await useCase.ExecuteAsync(
                    parcours.Id, idUeInexistante));

        mockParcours.Verify(
            repo => repo.AddUeAsync(
                It.IsAny<long>(), It.IsAny<long>()),
            Times.Never);
    }
}
