using Microsoft.EntityFrameworkCore;
using UniversiteDomain.Entities;
using UniversiteDomain.DataAdapters;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

public class ParcoursRepository(UniversiteDbContext context)
    : Repository<Parcours>(context), IParcoursRepository
{
    // OneToMany : ajout d'un etudiant

    public async Task<Parcours> AddEtudiantAsync(
        Parcours parcours, Etudiant etudiant)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(etudiant);

        return await AddEtudiantAsync(
            parcours.Id, etudiant.Id);
    }

    public async Task<Parcours> AddEtudiantAsync(
        long idParcours, long idEtudiant)
    {
        return await AddEtudiantAsync(
            idParcours, new long[] { idEtudiant });
    }

    // OneToMany : ajout de plusieurs etudiants

    public async Task<Parcours> AddEtudiantAsync(
        Parcours? parcours, List<Etudiant> etudiants)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(etudiants);

        return await AddEtudiantAsync(
            parcours.Id,
            etudiants.Select(e => e.Id).ToArray());
    }

    public async Task<Parcours> AddEtudiantAsync(
        long idParcours, long[] idEtudiants)
    {
        ArgumentNullException.ThrowIfNull(Context.Parcours);
        ArgumentNullException.ThrowIfNull(Context.Etudiants);
        ArgumentNullException.ThrowIfNull(idEtudiants);

        Parcours parcours = await Context.Parcours
            .Include(p => p.Inscrits)
            .FirstOrDefaultAsync(p => p.Id == idParcours)
            ?? throw new InvalidOperationException(
                "Parcours introuvable.");

        List<Etudiant> etudiants = await Context.Etudiants
            .Where(e => idEtudiants.Contains(e.Id))
            .ToListAsync();

        if (etudiants.Count != idEtudiants.Distinct().Count())
        {
            throw new InvalidOperationException(
                "Un ou plusieurs etudiants sont introuvables.");
        }

        parcours.Inscrits ??= new List<Etudiant>();

        foreach (Etudiant etudiant in etudiants)
        {
            etudiant.ParcoursSuivi = parcours;

            if (!parcours.Inscrits.Any(e => e.Id == etudiant.Id))
            {
                parcours.Inscrits.Add(etudiant);
            }
        }

        await Context.SaveChangesAsync();

        return parcours;
    }

    // ManyToMany : ajout d'une UE

    public async Task<Parcours> AddUeAsync(
        Parcours parcours, Ue ue)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(ue);

        return await AddUeAsync(parcours.Id, ue.Id);
    }

    public async Task<Parcours> AddUeAsync(
        long idParcours, long idUe)
    {
        return await AddUeAsync(
            idParcours, new long[] { idUe });
    }

    // ManyToMany : ajout de plusieurs UEs

    public async Task<Parcours> AddUeAsync(
        Parcours parcours, List<Ue> ues)
    {
        ArgumentNullException.ThrowIfNull(parcours);
        ArgumentNullException.ThrowIfNull(ues);

        return await AddUeAsync(
            parcours.Id,
            ues.Select(ue => ue.Id).ToArray());
    }

    public async Task<Parcours> AddUeAsync(
        long idParcours, long[] idUes)
    {
        ArgumentNullException.ThrowIfNull(Context.Parcours);
        ArgumentNullException.ThrowIfNull(Context.Ues);
        ArgumentNullException.ThrowIfNull(idUes);

        Parcours parcours = await Context.Parcours
            .Include(p => p.UesEnseignees)
            .FirstOrDefaultAsync(p => p.Id == idParcours)
            ?? throw new InvalidOperationException(
                "Parcours introuvable.");

        List<Ue> ues = await Context.Ues
            .Where(ue => idUes.Contains(ue.Id))
            .ToListAsync();

        if (ues.Count != idUes.Distinct().Count())
        {
            throw new InvalidOperationException(
                "Une ou plusieurs UEs sont introuvables.");
        }

        parcours.UesEnseignees ??= new List<Ue>();

        foreach (Ue ue in ues)
        {
            if (!parcours.UesEnseignees.Any(u => u.Id == ue.Id))
            {
                parcours.UesEnseignees.Add(ue);
            }
        }

        await Context.SaveChangesAsync();

        return parcours;
    }
}
