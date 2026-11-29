
using UniversiteDomain.Entities;

namespace UniversiteDomain.DataAdapters;

public interface IParcoursRepository : IRepository<Parcours>
{
    // Ajouter un étudiant dans un parcours
    Task<Parcours> AddEtudiantAsync(
        long idParcours, long idEtudiant);

    // Ajouter plusieurs étudiants dans un parcours
    Task<Parcours> AddEtudiantAsync(
        long idParcours, long[] idEtudiants);
}
