using UniversiteDomain.DataAdapters;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;
using UniversiteDomain.Util;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Create;

public class CreateEtudiantUseCase(IEtudiantRepository etudiantRepository)
{
    public async Task<Etudiant> ExecuteAsync(string numEtud, string nom, string prenom, string email)
    {
        var etudiant = new Etudiant
        {
            NumEtud = numEtud,
            Nom = nom,
            Prenom = prenom,
            Email = email
        };

        return await ExecuteAsync(etudiant);
    }

    public async Task<Etudiant> ExecuteAsync(Etudiant etudiant)
    {
        await CheckBusinessRules(etudiant);

        Etudiant et = await etudiantRepository.CreateAsync(etudiant);

        etudiantRepository.SaveChangesAsync().Wait();

        return et;
    }

    
    private async Task CheckBusinessRules(Etudiant etudiant)
    {
        ArgumentNullException.ThrowIfNull(etudiant);
        ArgumentNullException.ThrowIfNull(etudiant.NumEtud);
        ArgumentNullException.ThrowIfNull(etudiant.Email);
        ArgumentNullException.ThrowIfNull(etudiantRepository);

        // Vérifier si le numéro étudiant existe déjà
        List<Etudiant> existe = await etudiantRepository.FindByConditionAsync(
            e => e.NumEtud.Equals(etudiant.NumEtud));

        if (existe is { Count: > 0 })
            throw new DuplicateNumEtudException(
                etudiant.NumEtud + " - ce numéro d'étudiant est déjà affecté à un étudiant");

        // Vérifier le format de l'email
        if (!CheckEmail.IsValidEmail(etudiant.Email))
            throw new InvalidEmailException(etudiant.Email + " - Email mal formé");

        // Vérifier si l'email est déjà utilisé
        existe = await etudiantRepository.FindByConditionAsync(
            e => e.Email.Equals(etudiant.Email));

        if (existe is { Count: > 0 })
            throw new DuplicateEmailException(
                etudiant.Email + " est déjà affecté à un étudiant");

        // Vérifier la longueur du nom
        if (etudiant.Nom.Length < 3)
            throw new InvalidNomEtudiantException(
                etudiant.Nom + " incorrect - Le nom d'un étudiant doit contenir plus de 3 caractères");
    }

}