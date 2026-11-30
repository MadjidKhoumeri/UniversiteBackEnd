namespace UniversiteDomain.Entities;

public class Ue
{
    public long Id { get; set; }

    public string NumeroUe { get; set; } = String.Empty;

    public string Intitule { get; set; } = String.Empty;

    // ManyToMany : une UE est enseignee dans plusieurs parcours
    public List<Parcours>? EnseigneeDans { get; set; } = new();

    // Notes obtenues par les etudiants dans cette UE
    public List<Note> Notes { get; set; } = new();

    public override string ToString()
    {
        return "ID " + Id + " : " + NumeroUe + " - " + Intitule;
    }
}
