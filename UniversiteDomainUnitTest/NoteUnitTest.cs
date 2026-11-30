using NUnit.Framework;
using System.Linq.Expressions;
using Moq;
using UniversiteDomain.DataAdapters;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.NoteExceptions;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Exceptions.UeExceptions;
using UniversiteDomain.UseCases.NoteUseCases.Create;

namespace UniversiteDomainUnitTests;

public class NoteUnitTest
{
    private Mock<IEtudiantRepository> mockEtudiant = null!;
    private Mock<IUeRepository> mockUe = null!;
    private Mock<INoteRepository> mockNote = null!;
    private Mock<IRepositoryFactory> mockFactory = null!;

    private Etudiant etudiant = null!;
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
            Id = 1,
            NomParcours = "MIAGE",
            AnneeFormation = 1,
            UesEnseignees = new List<Ue> { ue }
        };

        etudiant = new Etudiant
        {
            Id = 1,
            NumEtud = "ET001",
            Nom = "Dupont",
            Prenom = "Jean",
            Email = "jean.dupont@example.com",
            ParcoursSuivi = parcours
        };

        mockEtudiant = new Mock<IEtudiantRepository>();
        mockUe = new Mock<IUeRepository>();
        mockNote = new Mock<INoteRepository>();
        mockFactory = new Mock<IRepositoryFactory>();

        List<Etudiant> etudiants =
            new List<Etudiant> { etudiant };

        List<Ue> ues =
            new List<Ue> { ue };

        mockEtudiant
            .Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Etudiant, bool>>>()))
            .ReturnsAsync(
                (Expression<Func<Etudiant, bool>> condition) =>
                    etudiants.Where(condition.Compile()).ToList());

        mockUe
            .Setup(repo => repo.FindByConditionAsync(
                It.IsAny<Expression<Func<Ue, bool>>>()))
            .ReturnsAsync(
                (Expression<Func<Ue, bool>> condition) =>
                    ues.Where(condition.Compile()).ToList());

        mockNote
            .Setup(repo => repo.FindByEtudiantAndUeAsync(
                It.IsAny<long>(), It.IsAny<long>()))
            .ReturnsAsync((Note?)null);

        mockNote
            .Setup(repo => repo.CreateAsync(It.IsAny<Note>()))
            .ReturnsAsync((Note note) => note);

        mockFactory
            .Setup(factory => factory.EtudiantRepository())
            .Returns(mockEtudiant.Object);

        mockFactory
            .Setup(factory => factory.UeRepository())
            .Returns(mockUe.Object);

        mockFactory
            .Setup(factory => factory.NoteRepository())
            .Returns(mockNote.Object);

        mockFactory
            .Setup(factory => factory.SaveChangesAsync())
            .Returns(Task.CompletedTask);
    }

    // Test 1, 2 et 3 : notes valides

    [TestCase(15.5f)]
    [TestCase(0f)]
    [TestCase(20f)]
    public async Task AddNoteValide(float valeur)
    {
        var useCase =
            new AddNoteEtudiantUseCase(mockFactory.Object);

        Note resultat = await useCase.ExecuteAsync(
            etudiant.Id, ue.Id, valeur);

        Assert.That(resultat.Valeur, Is.EqualTo(valeur));

        Assert.That(resultat.Etudiant.Id,
            Is.EqualTo(etudiant.Id));

        Assert.That(resultat.Ue.Id,
            Is.EqualTo(ue.Id));

        mockNote.Verify(
            repo => repo.CreateAsync(
                It.Is<Note>(n =>
                    n.Valeur == valeur &&
                    n.Etudiant.Id == etudiant.Id &&
                    n.Ue.Id == ue.Id)),
            Times.Once);

        mockFactory.Verify(
            factory => factory.SaveChangesAsync(),
            Times.Once);
    }

    // Test 4, 5 et 6 : notes invalides

    [TestCase(-1f)]
    [TestCase(21f)]
    [TestCase(float.NaN)]
    public void AddNoteInvalide(float valeur)
    {
        var useCase =
            new AddNoteEtudiantUseCase(mockFactory.Object);

        Assert.ThrowsAsync<InvalidNoteException>(
            async () => await useCase.ExecuteAsync(
                etudiant.Id, ue.Id, valeur));

        VerifierAucunEnregistrement();
    }

    // Test 7 : note deja existante

    [Test]
    public void AddNoteDejaExistante()
    {
        Note noteExistante = new Note
        {
            Valeur = 12f,
            Etudiant = etudiant,
            Ue = ue
        };

        mockNote
            .Setup(repo => repo.FindByEtudiantAndUeAsync(
                etudiant.Id, ue.Id))
            .ReturnsAsync(noteExistante);

        var useCase =
            new AddNoteEtudiantUseCase(mockFactory.Object);

        Assert.ThrowsAsync<DuplicateNoteException>(
            async () => await useCase.ExecuteAsync(
                etudiant.Id, ue.Id, 15f));

        VerifierAucunEnregistrement();
    }

    // Test 8 : UE hors parcours

    [Test]
    public void AddNoteUeHorsParcours()
    {
        parcours.UesEnseignees!.Clear();

        var useCase =
            new AddNoteEtudiantUseCase(mockFactory.Object);

        Assert.ThrowsAsync<UeHorsParcoursException>(
            async () => await useCase.ExecuteAsync(
                etudiant.Id, ue.Id, 15f));

        VerifierAucunEnregistrement();
    }

    // Test 9 : etudiant sans parcours

    [Test]
    public void AddNoteEtudiantSansParcours()
    {
        etudiant.ParcoursSuivi = null;

        var useCase =
            new AddNoteEtudiantUseCase(mockFactory.Object);

        Assert.ThrowsAsync<UeHorsParcoursException>(
            async () => await useCase.ExecuteAsync(
                etudiant.Id, ue.Id, 15f));

        VerifierAucunEnregistrement();
    }

    // Test 10 : etudiant inexistant

    [Test]
    public void AddNoteEtudiantInexistant()
    {
        var useCase =
            new AddNoteEtudiantUseCase(mockFactory.Object);

        Assert.ThrowsAsync<EtudiantNotFoundException>(
            async () => await useCase.ExecuteAsync(
                999, ue.Id, 15f));

        VerifierAucunEnregistrement();
    }

    // Test 11 : UE inexistante

    [Test]
    public void AddNoteUeInexistante()
    {
        var useCase =
            new AddNoteEtudiantUseCase(mockFactory.Object);

        Assert.ThrowsAsync<UeNotFoundException>(
            async () => await useCase.ExecuteAsync(
                etudiant.Id, 999, 15f));

        VerifierAucunEnregistrement();
    }

    private void VerifierAucunEnregistrement()
    {
        mockNote.Verify(
            repo => repo.CreateAsync(It.IsAny<Note>()),
            Times.Never);

        mockFactory.Verify(
            factory => factory.SaveChangesAsync(),
            Times.Never);
    }
}
