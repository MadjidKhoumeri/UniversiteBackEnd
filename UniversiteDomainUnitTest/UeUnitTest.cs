using NUnit.Framework;
using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.UseCases.UeUseCases.Create;

namespace UniversiteDomainUnitTests;

public class UeUnitTest
{
    [Test]
    public async Task CreateUeUseCase()
    {
        long id = 1;
        string numeroUe = "UE01";
        string intitule = "Ingenierie logicielle";

        Ue ueSansId = new Ue
        {
            NumeroUe = numeroUe,
            Intitule = intitule
        };

        // Creation du faux repository
        var mockUe = new Mock<IUeRepository>();

        var reponseFindByCondition = new List<Ue>();

        mockUe
            .Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(reponseFindByCondition);

        Ue ueCree = new Ue
        {
            Id = id,
            NumeroUe = numeroUe,
            Intitule = intitule
        };

        mockUe
            .Setup(repo => repo.CreateAsync(ueSansId))
            .ReturnsAsync(ueCree);

        // Creation de la fausse factory
        var mockFactory = new Mock<IRepositoryFactory>();

        mockFactory
            .Setup(factory => factory.UeRepository())
            .Returns(mockUe.Object);

        mockFactory
            .Setup(factory => factory.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Creation du use case
        CreateUeUseCase useCase =
            new CreateUeUseCase(mockFactory.Object);

        // Execution du use case
        var ueTestee = await useCase.ExecuteAsync(ueSansId);

        // Verification des resultats
        Assert.That(ueTestee.Id, Is.EqualTo(ueCree.Id));

        Assert.That(ueTestee.NumeroUe,
            Is.EqualTo(ueCree.NumeroUe));

        Assert.That(ueTestee.Intitule,
            Is.EqualTo(ueCree.Intitule));

        mockUe.Verify(
            repo => repo.CreateAsync(ueSansId),
            Times.Once);

        mockFactory.Verify(
            factory => factory.SaveChangesAsync(),
            Times.Once);
    }
}
