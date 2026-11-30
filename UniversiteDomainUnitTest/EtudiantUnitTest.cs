using NUnit.Framework;
using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.EtudiantUseCases.Create;

namespace UniversiteDomainUnitTests;

public class EtudiantUnitTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public async Task CreateEtudiantUseCase()
    {
        long id = 1;
        string numEtud = "et1";
        string nom = "Durant";
        string prenom = "Jean";
        string email = "jean.durant@etud.u-picardie.fr";

        Etudiant etudiantSansId = new Etudiant
        {
            NumEtud = numEtud,
            Nom = nom,
            Prenom = prenom,
            Email = email
        };

        var mockEtudiant = new Mock<IEtudiantRepository>();

        var reponseFindByCondition = new List<Etudiant>();

        mockEtudiant.Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(reponseFindByCondition);

        Etudiant etudiantCree = new Etudiant
        {
            Id = id,
            NumEtud = numEtud,
            Nom = nom,
            Prenom = prenom,
            Email = email
        };

        mockEtudiant.Setup(repo => repo.CreateAsync(etudiantSansId))
            .ReturnsAsync(etudiantCree);

        // Creation de la fausse factory
        var mockFactory = new Mock<IRepositoryFactory>();

        mockFactory
            .Setup(factory => factory.EtudiantRepository())
            .Returns(mockEtudiant.Object);

        mockFactory
            .Setup(factory => factory.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Injection de la factory dans le use case
        CreateEtudiantUseCase useCase =
            new CreateEtudiantUseCase(mockFactory.Object);

        var etudiantTeste =
            await useCase.ExecuteAsync(etudiantSansId);

        Assert.That(etudiantTeste.Id, Is.EqualTo(etudiantCree.Id));
        Assert.That(etudiantTeste.NumEtud, Is.EqualTo(etudiantCree.NumEtud));
        Assert.That(etudiantTeste.Nom, Is.EqualTo(etudiantCree.Nom));
        Assert.That(etudiantTeste.Prenom, Is.EqualTo(etudiantCree.Prenom));
        Assert.That(etudiantTeste.Email, Is.EqualTo(etudiantCree.Email));

        mockFactory.Verify(
            factory => factory.SaveChangesAsync(),
            Times.Once);
    }
}
