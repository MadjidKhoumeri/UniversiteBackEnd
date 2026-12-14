namespace UniversiteDomain.Entities;

public class Etudiant
{
    public long Id { get; set; }

    public string NumEtud { get; set; } = String.Empty;

    public string Nom { get; set; } = String.Empty;

    public string Prenom { get; set; } = String.Empty;

    public string Email { get; set; } = String.Empty;

    // OneToMany : parcours suivi par l'etudiant
    public Parcours? ParcoursSuivi { get; set; } = null;

    // OneToMany : notes obtenues par l'etudiant
    public List<Note> NotesObtenues { get; set; } = new();

    public override string ToString()
    {
        return "ID " + Id + " : " + NumEtud + " - "
            + Nom + " " + Prenom + " - " + Email;
    }
}
