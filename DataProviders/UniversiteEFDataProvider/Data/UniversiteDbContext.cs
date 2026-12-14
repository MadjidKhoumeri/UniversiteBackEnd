using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UniversiteDomain.Entities;

namespace UniversiteEFDataProvider.Data;

public class UniversiteDbContext : DbContext
{
    public static readonly ILoggerFactory consoleLogger =
        LoggerFactory.Create(builder => { builder.AddConsole(); });

    public UniversiteDbContext(
        DbContextOptions<UniversiteDbContext> options)
        : base(options)
    {
    }

    public UniversiteDbContext() : base()
    {
    }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseLoggerFactory(consoleLogger)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
    }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Proprietes de la table Etudiant

        // Cle primaire
        modelBuilder.Entity<Etudiant>()
            .HasKey(e => e.Id);

        // ManyToOne vers Parcours
        modelBuilder.Entity<Etudiant>()
            .HasOne(e => e.ParcoursSuivi)
            .WithMany(p => p.Inscrits);

        // OneToMany vers Note
        modelBuilder.Entity<Etudiant>()
            .HasMany(e => e.NotesObtenues)
            .WithOne(n => n.Etudiant);


        // Proprietes de la table Parcours

        // Cle primaire
        modelBuilder.Entity<Parcours>()
            .HasKey(p => p.Id);

        // OneToMany vers Etudiant
        modelBuilder.Entity<Parcours>()
            .HasMany(p => p.Inscrits)
            .WithOne(e => e.ParcoursSuivi);

        // ManyToMany vers Ue
        modelBuilder.Entity<Parcours>()
            .HasMany(p => p.UesEnseignees)
            .WithMany(ue => ue.EnseigneeDans);


        // Proprietes de la table Ue

        // Cle primaire
        modelBuilder.Entity<Ue>()
            .HasKey(ue => ue.Id);

        // ManyToMany vers Parcours
        modelBuilder.Entity<Ue>()
            .HasMany(ue => ue.EnseigneeDans)
            .WithMany(p => p.UesEnseignees);

        // OneToMany vers Note
        modelBuilder.Entity<Ue>()
            .HasMany(ue => ue.Notes)
            .WithOne(n => n.Ue);


        // Proprietes de la table Note

        // Cle primaire composite
        modelBuilder.Entity<Note>()
            .HasKey(n => new { n.EtudiantId, n.UeId });

        // ManyToOne vers Etudiant
        modelBuilder.Entity<Note>()
            .HasOne(n => n.Etudiant)
            .WithMany(e => e.NotesObtenues);

        // ManyToOne vers Ue
        modelBuilder.Entity<Note>()
            .HasOne(n => n.Ue)
            .WithMany(ue => ue.Notes);
    }

    // Les datasets

    public DbSet<Parcours>? Parcours { get; set; }

    public DbSet<Etudiant>? Etudiants { get; set; }

    public DbSet<Ue>? Ues { get; set; }

    public DbSet<Note>? Notes { get; set; }
}
