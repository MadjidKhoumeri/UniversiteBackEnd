using NUnit.Framework;
using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.ParcoursUseCases.Create;
using UniversiteDomain.UseCases.ParcoursUseCases.EtudiantDansParcours;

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

        var mockParcours = new Mock<IParcoursRepository>();

        var reponseFindByCondition = new List<Parcours>();

        mockParcours.Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(reponseFindByCondition);

        Parcours parcoursCree = new Parcours
        {
            Id = id,
            NomParcours = nomParcours,
            AnneeFormation = anneeFormation
        };

        mockParcours.Setup(repo => repo.CreateAsync(parcoursSansId))
            .ReturnsAsync(parcoursCree);

        // Creation de la fausse factory
        var mockFactory = new Mock<IRepositoryFactory>();

        mockFactory
            .Setup(factory => factory.ParcoursRepository())
            .Returns(mockParcours.Object);

        mockFactory
            .Setup(factory => factory.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Injection de la factory dans le use case
        CreateParcoursUseCase useCase =
            new CreateParcoursUseCase(mockFactory.Object);

        var parcoursTeste =
            await useCase.ExecuteAsync(parcoursSansId);

        Assert.That(parcoursTeste.Id,
            Is.EqualTo(parcoursCree.Id));

        Assert.That(parcoursTeste.NomParcours,
            Is.EqualTo(parcoursCree.NomParcours));

        Assert.That(parcoursTeste.AnneeFormation,
            Is.EqualTo(parcoursCree.AnneeFormation));

        mockFactory.Verify(
            factory => factory.SaveChangesAsync(),
            Times.Once);
    }

    [Test]
    public async Task AddEtudiantDansParcoursUseCase()
    {
        long idEtudiant = 1;
        long idParcours = 3;

        Etudiant etudiant = new Etudiant
        {
            Id = 1,
            NumEtud = "1",
            Nom = "nom1",
            Prenom = "prenom1",
            Email = "1"
        };

        Parcours parcours = new Parcours
        {
            Id = 3,
            NomParcours = "Ue 3",
            AnneeFormation = 1
        };

        // Initialisation des faux repositories
        var mockEtudiant = new Mock<IEtudiantRepository>();
        var mockParcours = new Mock<IParcoursRepository>();

        List<Etudiant> etudiants = new List<Etudiant>();
        etudiants.Add(etudiant);

        mockEtudiant
            .Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(
                (Expression<Func<Etudiant, bool>> condition) =>
                    etudiants.Where(condition.Compile()).ToList());

        List<Parcours> parcourses = new List<Parcours>();
        parcourses.Add(parcours);

        Parcours parcoursFinal = new Parcours
        {
            Id = 3,
            NomParcours = "Ue 3",
            AnneeFormation = 1,
            Inscrits = new List<Etudiant> { etudiant }
        };

        mockParcours
            .Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Parcours, bool>>>()))
            .ReturnsAsync(
                (Expression<Func<Parcours, bool>> condition) =>
                    parcourses.Where(condition.Compile()).ToList());

        mockParcours
            .Setup(repo => repo.AddEtudiantAsync(
                idParcours, idEtudiant))
            .ReturnsAsync(parcoursFinal);

        // Creation de la fausse factory
        var mockFactory = new Mock<IRepositoryFactory>();

        mockFactory
            .Setup(factory => factory.EtudiantRepository())
            .Returns(mockEtudiant.Object);

        mockFactory
            .Setup(factory => factory.ParcoursRepository())
            .Returns(mockParcours.Object);

        // Injection de la factory dans le use case
        AddEtudiantDansParcoursUseCase useCase =
            new AddEtudiantDansParcoursUseCase(mockFactory.Object);

        // Appel du use case
        var parcoursTest =
            await useCase.ExecuteAsync(idParcours, idEtudiant);

        // Verification du resultat
        Assert.That(parcoursTest.Id,
            Is.EqualTo(parcoursFinal.Id));

        Assert.That(parcoursTest.Inscrits, Is.Not.Null);

        Assert.That(parcoursTest.Inscrits!.Count,
            Is.EqualTo(1));

        Assert.That(parcoursTest.Inscrits[0].Id,
            Is.EqualTo(idEtudiant));

        mockParcours.Verify(
            repo => repo.AddEtudiantAsync(idParcours, idEtudiant),
            Times.Once);
    }
}
