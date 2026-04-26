using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using UA3_ProgrammationBureau.Data;
using UA3_ProgrammationBureau.Models;

namespace UA3_ProgrammationBureau.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly BibliothequeContext _db;

    public MainViewModel(BibliothequeContext db)
    {
        _db = db;

        Livres = new ObservableCollection<LivreView>();
        Auteurs = new ObservableCollection<AuteurItem>();
        Editeurs = new ObservableCollection<EditeurItem>();
        Membres = new ObservableCollection<MembreItem>();
        Emprunts = new ObservableCollection<EmpruntItem>();
        Categories = new ObservableCollection<CategorieItem>();
        Fiches = new ObservableCollection<FicheItem>();
    }

    // =========================
    // COLLECTIONS UI
    // =========================
    public ObservableCollection<LivreView> Livres { get; }
    public ObservableCollection<AuteurItem> Auteurs { get; }
    public ObservableCollection<EditeurItem> Editeurs { get; }
    public ObservableCollection<MembreItem> Membres { get; }
    public ObservableCollection<EmpruntItem> Emprunts { get; }
    public ObservableCollection<CategorieItem> Categories { get; }
    public ObservableCollection<FicheItem> Fiches { get; }

    // =========================
    // LOAD GLOBAL
    // =========================
    public async Task LoadAsync()
    {
        await LoadLivres();
        await LoadPickers();
        await LoadExtras();
    }

    // =========================
    // LIVRES
    // =========================
    public async Task LoadLivres()
    {
        var data = await _db.Livres
            .Include(l => l.Auteur)
            .Include(l => l.Editeur)
            .Include(l => l.FicheDetail)
            .AsNoTracking()
            .Select(l => new LivreView
            {
                ID = l.LivreId,
                Titre = l.Titre,
                Auteur = l.Auteur != null ? l.Auteur.Nom : "",
                Disponible = l.Disponible
            })
            .ToListAsync();

        Livres.Clear();
        foreach (var item in data)
            Livres.Add(item);
    }

    // =========================
    // PICKERS
    // =========================
    public async Task LoadPickers()
    {
        Auteurs.Clear();
        Editeurs.Clear();
        Membres.Clear();
        Emprunts.Clear();

        foreach (var a in await _db.Auteurs.AsNoTracking()
            .Select(a => new AuteurItem
            {
                AuteurId = a.AuteursId,
                NomComplet = a.Nom,
                Pays = a.Pays
            }).ToListAsync())
            Auteurs.Add(a);

        foreach (var e in await _db.Editeurs.AsNoTracking()
            .Select(e => new EditeurItem
            {
                editeurId = e.EditeurId,
                NomE = e.Nom,
                AdresseE = e.Adresse
            }).ToListAsync())
            Editeurs.Add(e);

        foreach (var m in await _db.Membres.AsNoTracking()
            .Select(m => new MembreItem
            {
                MembreId = m.MembreId,
                NomComplet = m.Prenom + " " + m.Nom,
                Email = m.Email,
                DateInscription = m.DateInscription
            }).ToListAsync())
            Membres.Add(m);

        foreach (var e in await _db.Emprunts
            .Include(x => x.Membre)
            .Include(x => x.Livre)
            .AsNoTracking()
            .ToListAsync())
        {
            Emprunts.Add(new EmpruntItem
            {
                empruntId = e.EmpruntId,
                NomMembre = e.Membre?.Prenom + " " + e.Membre?.Nom,
                TitreLivre = e.Livre?.Titre,
                DateEmprunt = e.DateEmprunt,
                DateRetourPrevue = (DateTime)e.DateRetourPrevue,
                DateRetourEffective = e.DateRetourEffective,
                PrixTotal = e.PrixTotal
            });
        }
    }

    // =========================
    // EXTRAS
    // =========================
    public async Task LoadExtras()
    {
        Categories.Clear();
        Fiches.Clear();

        foreach (var c in await _db.Categories.AsNoTracking()
            .Select(c => new CategorieItem
            {
                CategorieId = c.CategorieId,
                Nom = c.Nom
            }).ToListAsync())
            Categories.Add(c);

        foreach (var f in await _db.FicheDetails.AsNoTracking()
            .Select(f => new FicheItem
            {
                Id = (int)f.FicheDetailId,
                ISBN = f.ISBN,
                Resume = f.Resume
            }).ToListAsync())
            Fiches.Add(f);
    }

    // =========================
    // ADD METHODS
    // =========================
    public async Task AddAuteur(string nom, string pays)
    {
        _db.Auteurs.Add(new Auteur { Nom = nom, Pays = pays });
        await _db.SaveChangesAsync();
        await LoadPickers();
    }

    public async Task AddLivre(string titre, int auteurId, int editeurId)
    {
        _db.Livres.Add(new Livre
        {
            Titre = titre,
            AuteursId = auteurId,
            EditeurId = editeurId,
            Disponible = true
        });

        await _db.SaveChangesAsync();
        await LoadLivres();
    }

    public async Task AddCategorie(string nom)
    {
        _db.Categories.Add(new Categorie { Nom = nom });
        await _db.SaveChangesAsync();
        await LoadExtras();
    }

    public async Task AddFicheDetail(string isbn, int pages, DateTime datePub, string resume)
    {
        _db.FicheDetails.Add(new FicheDetail
        {
            ISBN = isbn,
            NombrePages = pages,
            DatePublication = datePub,
            Resume = resume
        });

        await _db.SaveChangesAsync();
        await LoadExtras();
    }

    public async Task AddEmprunt(int membreId, int livreId)
    {
        var livre = await _db.Livres.FindAsync(livreId);
        if (livre != null) livre.Disponible = false;

        _db.Emprunts.Add(new Emprunt
        {
            MembreId = membreId,
            LivreId = livreId,
            DateEmprunt = DateTime.Now,
            DateRetourPrevue = DateTime.Now.AddDays(14),
            PrixTotal = 0
        });

        await _db.SaveChangesAsync();
        await LoadLivres();
    }

    public async Task ReturnBook(int empruntId)
    {
        var emprunt = await _db.Emprunts.FindAsync(empruntId);
        if (emprunt == null) return;

        emprunt.DateRetourEffective = DateTime.Now;

        var livre = await _db.Livres.FindAsync(emprunt.LivreId);
        if (livre != null) livre.Disponible = true;

        await _db.SaveChangesAsync();
        await LoadLivres();
    }

    // =========================
    // SEARCH
    // =========================
    public async Task Search(string text)
    {
        text = text?.ToLower() ?? "";

        var result = await _db.Livres
            .Include(l => l.Auteur)
            .AsNoTracking()
            .Where(l => l.Titre.ToLower().Contains(text))
            .Select(l => new LivreView
            {
                ID = l.LivreId,
                Titre = l.Titre,
                Auteur = l.Auteur.Nom,
                Disponible = l.Disponible
            })
            .ToListAsync();

        Livres.Clear();
        foreach (var item in result)
            Livres.Add(item);
    }

    // =========================
    // PROPERTY CHANGED
    // =========================
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

// =========================
// DTO UI MODELS (propres)
// =========================
public class LivreView
{
    public int ID { get; set; }
    public string Titre { get; set; } = "";
    public string Auteur { get; set; } = "";
    public bool Disponible { get; set; }
}

public class AuteurItem
{
    public int AuteurId { get; set; }
    public string NomComplet { get; set; } = "";
    public string Pays { get; set; } = "";
}

public class EditeurItem
{
    public int editeurId { get; set; }
    public string NomE { get; set; } = "";
    public string AdresseE { get; set; } = "";
}

public class MembreItem
{
    public int MembreId { get; set; }
    public string NomComplet { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime DateInscription { get; set; }
}

public class EmpruntItem
{
    public int empruntId { get; set; }
    public string NomMembre { get; set; } = "";
    public string TitreLivre { get; set; } = "";
    public DateTime DateEmprunt { get; set; }
    public DateTime DateRetourPrevue { get; set; }
    public DateTime? DateRetourEffective { get; set; }
    public decimal PrixTotal { get; set; }

    public string Statut =>
        DateRetourEffective == null ? "En cours" : "Retourné";
}

public class CategorieItem
{
    public int CategorieId { get; set; }
    public string Nom { get; set; } = "";
}

public class FicheItem
{
    public int Id { get; set; }
    public string ISBN { get; set; } = "";
    public string Resume { get; set; } = "";
}