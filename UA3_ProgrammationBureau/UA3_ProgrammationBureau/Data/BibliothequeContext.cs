using Microsoft.EntityFrameworkCore;
using UA3_ProgrammationBureau.Models;

namespace UA3_ProgrammationBureau.Data;

public class BibliothequeContext : DbContext
{
    public BibliothequeContext(DbContextOptions<BibliothequeContext> options)
        : base(options)
    {
    }

    // ======================
    // TABLES
    // ======================
    public DbSet<Auteur> Auteurs => Set<Auteur>();
    public DbSet<Livre> Livres => Set<Livre>();
    public DbSet<Membre> Membres => Set<Membre>();
    public DbSet<Emprunt> Emprunts => Set<Emprunt>();
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<FicheDetail> FicheDetails => Set<FicheDetail>();
    public DbSet<Editeur> Editeurs => Set<Editeur>();
    public DbSet<LivreCategorie> LivreCategories => Set<LivreCategorie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ======================
        // AUTEUR
        // ======================
        modelBuilder.Entity<Auteur>()
            .ToTable("Auteurs");

        // ======================
        // EDITEUR
        // ======================
        modelBuilder.Entity<Editeur>()
            .ToTable("Editeurs");

        // ======================
        // CATEGORIE
        // ======================
        modelBuilder.Entity<Categorie>()
            .ToTable("Categories");

        // ======================
        // LIVRE
        // ======================
        modelBuilder.Entity<Livre>(entity =>
        {
            entity.ToTable("Livres");

            entity.HasKey(l => l.LivreId);

            entity.Property(l => l.LivreId)
                  .HasColumnName("LivresId");

            entity.Property(l => l.PrixLocation)
                  .HasColumnType("decimal(18,2)");

            // Auteur
            entity.HasOne(l => l.Auteur)
                  .WithMany(a => a.Livres)
                  .HasForeignKey(l => l.AuteursId);

            // Editeur
            entity.HasOne(l => l.Editeur)
                  .WithMany(e => e.Livres)
                  .HasForeignKey(l => l.EditeurId);
        });

        // ======================
        // EMPRUNT (FIXÉ)
        // ======================
        modelBuilder.Entity<Emprunt>(entity =>
        {
            entity.ToTable("Emprunts");

            entity.HasKey(e => e.EmpruntId);

            entity.Property(e => e.EmpruntId)
                  .HasColumnName("Id");

            entity.Property(e => e.LivreId)
                  .HasColumnName("LivreId");

            entity.Property(e => e.PrixTotal)
                  .HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.Livre)
                  .WithMany(l => l.Emprunts)
                  .HasForeignKey(e => e.LivreId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Membre)
                  .WithMany(m => m.Emprunts)
                  .HasForeignKey(e => e.MembreId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ===================================================
        //             FICHE DETAIL (FIX MAJEUR)
        // ===================================================
        modelBuilder.Entity<FicheDetail>(entity =>
        {
            entity.ToTable("FicheDetails");

            entity.HasKey(f => f.FicheDetailId);

            entity.HasOne(f => f.Livre)
                  .WithOne(l => l.FicheDetail)
                  .HasForeignKey<Livre>(l => l.FicheDetailId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ======================
        // MANY TO MANY
        // ======================
        modelBuilder.Entity<LivreCategorie>()
            .HasKey(x => new { x.LivreId, x.CategorieId });

        modelBuilder.Entity<LivreCategorie>()
            .HasOne(x => x.Livre)
            .WithMany(l => l.LivreCategories)
            .HasForeignKey(x => x.LivreId);

        modelBuilder.Entity<LivreCategorie>()
            .HasOne(x => x.Categorie)
            .WithMany(c => c.LivreCategories)
            .HasForeignKey(x => x.CategorieId);
    }
}