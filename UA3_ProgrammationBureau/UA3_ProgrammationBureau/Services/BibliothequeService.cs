using Microsoft.EntityFrameworkCore;
using UA3_ProgrammationBureau.Data;
using UA3_ProgrammationBureau.Models;

namespace UA3_ProgrammationBureau.Services;

public class BibliothequeService
{
    private readonly BibliothequeContext _context;

    public BibliothequeService(BibliothequeContext context)
    {
        _context = context;
    }

    // =====================================================
    // ===================== LIVRES ========================
    // =====================================================

    public async Task<List<Livre>> GetLivresAsync()
    {
        return await _context.Livres
            .Include(l => l.Auteur)
            .Include(l => l.Editeur)
            .Include(l => l.FicheDetail)
            .Include(l => l.LivreCategories)
                .ThenInclude(lc => lc.Categorie)
            .ToListAsync();
    }

    public async Task<Livre?> GetLivreByIdAsync(int id)
    {
        return await _context.Livres
            .Include(l => l.Auteur)
            .Include(l => l.Editeur)
            .FirstOrDefaultAsync(l => l.LivreId == id);
    }

    public async Task AddLivreAsync(Livre livre)
    {
        _context.Livres.Add(livre);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateLivreAsync(Livre livre)
    {
        _context.Livres.Update(livre);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteLivreAsync(int id)
    {
        var livre = await _context.Livres
            .Include(l => l.LivreCategories)
            .FirstOrDefaultAsync(l => l.LivreId == id);

        if (livre != null)
        {
            _context.Livres.Remove(livre);
            await _context.SaveChangesAsync();
        }
    }

    // =====================================================
    // ===================== AUTEURS =======================
    // =====================================================

    public async Task<List<Auteur>> GetAuteursAsync()
        => await _context.Auteurs.ToListAsync();

    public async Task AddAuteurAsync(Auteur auteur)
    {
        _context.Auteurs.Add(auteur);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAuteurAsync(Auteur auteur)
    {
        _context.Auteurs.Update(auteur);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAuteurAsync(int id)
    {
        var auteur = await _context.Auteurs.FindAsync(id);
        if (auteur != null)
        {
            _context.Auteurs.Remove(auteur);
            await _context.SaveChangesAsync();
        }
    }

    // =====================================================
    // ===================== EDITEURS ======================
    // =====================================================

    public async Task<List<Editeur>> GetEditeursAsync()
        => await _context.Editeurs.ToListAsync();

    public async Task AddEditeurAsync(Editeur editeur)
    {
        _context.Editeurs.Add(editeur);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateEditeurAsync(Editeur editeur)
    {
        _context.Editeurs.Update(editeur);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteEditeurAsync(int id)
    {
        var editeur = await _context.Editeurs.FindAsync(id);
        if (editeur != null)
        {
            _context.Editeurs.Remove(editeur);
            await _context.SaveChangesAsync();
        }
    }

    // =====================================================
    // ===================== MEMBRES =======================
    // =====================================================

    public async Task<List<Membre>> GetMembresAsync()
        => await _context.Membres.ToListAsync();

    public async Task AddMembreAsync(Membre membre)
    {
        _context.Membres.Add(membre);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateMembreAsync(Membre membre)
    {
        _context.Membres.Update(membre);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteMembreAsync(int id)
    {
        var membre = await _context.Membres.FindAsync(id);
        if (membre != null)
        {
            _context.Membres.Remove(membre);
            await _context.SaveChangesAsync();
        }
    }

    // =====================================================
    // ===================== EMPRUNTS ======================
    // =====================================================

    public async Task<List<Emprunt>> GetEmpruntsAsync()
    {
        return await _context.Emprunts
            .Include(e => e.Livre)
            .Include(e => e.Membre)
            .ToListAsync();
    }

    public async Task AddEmpruntAsync(Emprunt emprunt)
    {
        var livre = await _context.Livres.FindAsync(emprunt.LivreId);
        if (livre != null)
            livre.Disponible = false;

        _context.Emprunts.Add(emprunt);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateEmpruntAsync(Emprunt emprunt)
    {
        _context.Emprunts.Update(emprunt);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteEmpruntAsync(int id)
    {
        var emprunt = await _context.Emprunts.FindAsync(id);

        if (emprunt != null)
        {
            // logique métier : libérer livre si pas encore retourné
            var livre = await _context.Livres.FindAsync(emprunt.LivreId);
            if (livre != null)
                livre.Disponible = true;

            _context.Emprunts.Remove(emprunt);
            await _context.SaveChangesAsync();
        }
    }

    // =====================================================
    // ===================== RETOUR LIVRE ==================
    // =====================================================

    public async Task RetournerLivreAsync(int empruntId)
    {
        var emprunt = await _context.Emprunts
            .Include(e => e.Livre)
            .FirstOrDefaultAsync(e => e.EmpruntId == empruntId);

        if (emprunt != null)
        {
            emprunt.DateRetourEffective = DateTime.Now;

            if (emprunt.Livre != null)
                emprunt.Livre.Disponible = true;

            await _context.SaveChangesAsync();
        }
    }

    // =====================================================
    // ===================== CATEGORIES ====================
    // =====================================================

    public async Task<List<Categorie>> GetCategoriesAsync()
        => await _context.Categories.ToListAsync();

    public async Task AddCategorieAsync(Categorie categorie)
    {
        _context.Categories.Add(categorie);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCategorieAsync(Categorie categorie)
    {
        _context.Categories.Update(categorie);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCategorieAsync(int id)
    {
        var categorie = await _context.Categories.FindAsync(id);
        if (categorie != null)
        {
            _context.Categories.Remove(categorie);
            await _context.SaveChangesAsync();
        }
    }

    // =====================================================
    // ===================== FICHE DETAIL ==================
    // =====================================================

    public async Task<List<FicheDetail>> GetFichesAsync()
    {
        return await _context.FicheDetails
            .Include(f => f.Livre)
            .ToListAsync();
    }

    public async Task AddFicheDetailAsync(FicheDetail fiche)
    {
        _context.FicheDetails.Add(fiche);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateFicheDetailAsync(FicheDetail fiche)
    {
        _context.FicheDetails.Update(fiche);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteFicheDetailAsync(int id)
    {
        var fiche = await _context.FicheDetails.FindAsync(id);
        if (fiche != null)
        {
            _context.FicheDetails.Remove(fiche);
            await _context.SaveChangesAsync();
        }
    }
}