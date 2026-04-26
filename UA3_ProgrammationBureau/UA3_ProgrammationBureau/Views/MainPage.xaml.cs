using Microsoft.EntityFrameworkCore;
using UA3_ProgrammationBureau.Data;
using UA3_ProgrammationBureau.Models;
using UA3_ProgrammationBureau.ViewModels;

namespace UA3_ProgrammationBureau.Views;

public partial class MainPage : ContentPage
{
    private readonly BibliothequeContext _db;
    private CollectionView? _currentCollectionView;
    private bool _isBusy;

    public MainPage(BibliothequeContext db)
    {
        InitializeComponent();
        _db = db;

        Loaded += async (_, __) => await ChargerTout();

        // État initial conforme au XAML
        HideAll();
        MenuBoutton.IsVisible = false;
        TexboxAffiche.Text = "UA3 : DE WPF A MAUI";
        Page_Acceuil.IsVisible = true;
        ChoixBoutton("Demarrage");
    }

    // =====================================================
    //          CHARGEMENT DES DONNÉES
    // =====================================================
    private async Task ChargerTout()
    {
        if (_isBusy) return;
        _isBusy = true;

        try
        {
            var livresDb = await _db.Livres.AsNoTracking().Include(l => l.Auteur).ToListAsync();
            var auteursDb = await _db.Auteurs.AsNoTracking().ToListAsync();
            var categoriesDb = await _db.Categories.AsNoTracking().ToListAsync();
            var editeursDb = await _db.Editeurs.AsNoTracking().ToListAsync();
            var fichesDb = await _db.FicheDetails.AsNoTracking().ToListAsync();
            var membresDb = await _db.Membres.AsNoTracking().ToListAsync();
            var empruntsDb = await _db.Emprunts.AsNoTracking()
                                    .Include(e => e.Membre)
                                    .Include(e => e.Livre)
                                    .ToListAsync();

            cvLivres.ItemsSource = livresDb.Select(l => new LivreView { ID = l.LivreId, Titre = l.Titre, Auteur = l.Auteur?.Nom ?? "N/A", Disponible = l.Disponible }).ToList();
            cvAuteurs.ItemsSource = auteursDb.Select(a => new AuteurView { ID = a.AuteursId, Nom = a.Nom, Pays = a.Pays }).ToList();
            cvCategories.ItemsSource = categoriesDb.Select(c => new CategorieView { ID = c.CategorieId, Nom = c.Nom }).ToList();
            cvEditeurs.ItemsSource = editeursDb.Select(e => new EditeurView { ID = e.EditeurId, Nom = e.Nom, Adresse = e.Adresse }).ToList();
            cvFiches.ItemsSource = fichesDb.Select(f => new FicheView { ID = (int)f.FicheDetailId, ISBN = f.ISBN, Pages = f.NombrePages }).ToList();
            cvMembres.ItemsSource = membresDb.Select(m => new MembreView { ID = m.MembreId, NomComplet = $"{m.Prenom} {m.Nom}", Email = m.Email }).ToList();
            cvEmprunts.ItemsSource = empruntsDb.Select(e => new EmpruntView { ID = e.EmpruntId, Membre = $"{e.Membre?.Prenom} {e.Membre?.Nom}", Livre = e.Livre?.Titre ?? "Inconnu", RetourPrevue = e.DateRetourPrevue }).ToList();

            // Mise à jour des Pickers pour les formulaires
            cbMembre.ItemsSource = (List<MembreView>)cvMembres.ItemsSource;
            cbLivre.ItemsSource = livresDb.Where(l => l.Disponible).ToList();
            cbEmpruntRetour.ItemsSource = empruntsDb.Where(e => e.DateRetourEffective == null).Select(e => new { ID = e.EmpruntId, EmprunteurLivre = $"{e.Membre.Nom} - {e.Livre.Titre}" }).ToList();
        }
        catch (Exception ex) { await DisplayAlert("Erreur", ex.Message, "OK"); }
        finally { _isBusy = false; }
    }

    // =====================================================
    //                GESTION DES ONGLETS D'AJOUT
    // =====================================================
    private async Task SwitchTabAsync(string tabName)
    {
        TabContentLivre.IsVisible = TabContentAuteur.IsVisible = TabContentCat.IsVisible =
        TabContentMembre.IsVisible = TabContentFicheDetail.IsVisible = false;

        switch (tabName)
        {
            case "Livre":
                TabContentLivre.IsVisible = true;
                cbAuteurLivre.ItemsSource = await _db.Auteurs.ToListAsync();
                cbCategorieLivre.ItemsSource = await _db.Categories.ToListAsync();
                cbEditeurLivre.ItemsSource = await _db.Editeurs.ToListAsync();
                cbFicheDetailLivre.ItemsSource = await _db.FicheDetails.ToListAsync();
                break;
            case "Auteur": TabContentAuteur.IsVisible = true; break;
            case "Cat": TabContentCat.IsVisible = true; break;
            case "Editeur": TabContentMembre.IsVisible = true; break;
            case "FicheDetail":
                TabContentFicheDetail.IsVisible = true;
                cbLivreFicheDetail.ItemsSource = await _db.Livres.ToListAsync();
                break;
        }
    }

    // Événements boutons Formulaire Ajout
    private async void TabLivre_Clicked(object sender, EventArgs e) => await SwitchTabAsync("Livre");
    private async void TabAuteur_Clicked(object sender, EventArgs e) => await SwitchTabAsync("Auteur");
    private async void TabCat_Clicked(object sender, EventArgs e) => await SwitchTabAsync("Cat");
    private async void TabFicheDetail_Clicked(object sender, EventArgs e) => await SwitchTabAsync("FicheDetail");
    private async void TabEditeur_Clicked(object sender, EventArgs e) => await SwitchTabAsync("Editeur");

    // =====================================================
    //                NAVIGATION & LOCATION
    // =====================================================
    private async void TabListeEmprunt_Clicked(object sender, EventArgs e)
    {        
        HideAll();
        SetHeader("ID", "Membre", "Livre", "Retour prévue", "Retour réel", "Pénalité");
        ZoneGestion.IsVisible = true;
        HeaderGrid.IsVisible = true;
        TabEmprunt.IsVisible = true;
        cvEmprunts.IsVisible = true;
        FormEmprunt.IsVisible = false;
        FormRetour.IsVisible = false;

        _currentCollectionView = cvEmprunts;
        TexboxAffiche.Text = "LISTE EMPRUNTS";
        ChoixBoutton("Gestion");
        await ChargerTout();
    }

    private void TabFormEmprunt_Clicked(object sender, EventArgs e)
    {
        cvEmprunts.IsVisible = false;
        FormEmprunt.IsVisible = true;
        FormRetour.IsVisible = false;
        TexboxAffiche.Text = "EMPRUNTER";
    }

    private void TabRetour_Clicked(object sender, EventArgs e)
    {
        cvEmprunts.IsVisible = false;
        FormEmprunt.IsVisible = false;
        FormRetour.IsVisible = true;
        TexboxAffiche.Text = "RETOURNER";
        //await ChargerEmpruntsPourRetour();
    }

    // =====================================================
    //                NAVIGATION MENU GAUCHE
    // =====================================================
    private async void AfficherLivres_Clicked(object sender, EventArgs e)
    {
        // On définit l'entête spécifique aux livres
        SetHeader("ID","Titre", "Auteur", "Disponibilité");

        HideAll();
        ZoneGestion.IsVisible = cvLivres.IsVisible = true;
        _currentCollectionView = cvLivres;
        TexboxAffiche.Text = "LIVRES";
        ChoixBoutton("Gestion");
        await ChargerTout();
    }

    private async void AfficherAuteurs_Clicked(object sender, EventArgs e)
    {
        // On définit l'entête spécifique aux auteurs
        SetHeader("ID", "Nom Complet", "Pays");

        HideAll();
        ZoneGestion.IsVisible = cvAuteurs.IsVisible = true;
        _currentCollectionView = cvAuteurs;
        TexboxAffiche.Text = "AUTEURS";
        ChoixBoutton("Gestion");
        await ChargerTout();
    }

    private async void AfficherCategories_Clicked(object sender, EventArgs e)
    {
        // On définit l'entête spécifique aux catégories
        SetHeader("ID", "Nom de la Catégorie");

        HideAll();
        ZoneGestion.IsVisible = cvCategories.IsVisible = true;
        _currentCollectionView = cvCategories;
        TexboxAffiche.Text = "CATÉGORIES";
        ChoixBoutton("Gestion");
        await ChargerTout();
    }

    private async void AfficherEditeurs_Clicked(object sender, EventArgs e)
    {
        SetHeader("ID","Nom de l'Éditeur", "Adresse / Siège Social");

        HideAll();
        ZoneGestion.IsVisible = cvEditeurs.IsVisible = true;
        _currentCollectionView = cvEditeurs;
        TexboxAffiche.Text = "ÉDITEURS";
        ChoixBoutton("Gestion");
        await ChargerTout();
    }

    private async void AfficherFiche_Clicked(object sender, EventArgs e)
    {
        // 1. Titres de l'entête
        SetHeader("Titre", "ISBN", "Pages", "Publication");

        // 2. Visibilité
        HideAll();
        ZoneGestion.IsVisible = true;
        cvFiches.IsVisible = true;

        // 3. État de l'interface
        _currentCollectionView = cvFiches;
        TexboxAffiche.Text = "FICHES";
        ChoixBoutton("Gestion");

        // 4. Chargement explicite (pour être sûr que les données s'affichent)
        cvFiches.ItemsSource = await _db.FicheDetails.ToListAsync();
    }

    private async void AfficherMembres_Clicked(object sender, EventArgs e)
    {
        SetHeader("ID", "Nom Complet", "Email", "Date d'Inscription");

        HideAll();
        ZoneGestion.IsVisible = cvMembres.IsVisible = true;
        _currentCollectionView = cvMembres;
        TexboxAffiche.Text = "MEMBRES";
        ChoixBoutton("Gestion");
        await ChargerTout();
    }

    // =====================================================
    //                BARRE D'ACTION (RECHERCHE/CRUD)
    // =====================================================
    private async void Ajouter_Clicked(object sender, EventArgs e)
    {
        HideAll();
        if (_currentCollectionView == cvMembres)
        {
            NouveauMembre.IsVisible = true;
            TexboxAffiche.Text = "AJOUT MEMBRE";
        }
        else
        {
            FormAjout.IsVisible = true;
            if (_currentCollectionView == cvLivres) await SwitchTabAsync("Livre");
            else if (_currentCollectionView == cvAuteurs) await SwitchTabAsync("Auteur");
            else if (_currentCollectionView == cvCategories) await SwitchTabAsync("Cat");
            else if (_currentCollectionView == cvEditeurs) await SwitchTabAsync("Editeur");
            else if (_currentCollectionView == cvFiches) await SwitchTabAsync("FicheDetail");
        }
    }

    // Gardez vos méthodes Modifier_Clicked, Supprimer_Clicked et Rechercher_Clicked telles quelles, 
    // elles sont déjà compatibles.
    private bool _isEditEmprunt = false;
    private int _editEmpruntId = 0;
    private async void Modifier_Clicked(object sender, EventArgs e)
    {
        var selection = _currentCollectionView?.SelectedItem;

        if (selection == null)
        {
            await DisplayAlert("Attention", "Veuillez sélectionner un élément.", "OK");
            return;
        }

        try
        {
            HideAll();

            // =========================
            // LIVRE
            // =========================
            if (selection is LivreView lv)
            {
                var livre = await _db.Livres.FindAsync(lv.ID);
                if (livre == null) return;

                string choix = await DisplayActionSheet("Modifier Livre", "Annuler", null,
                    "Titre", "Prix", "Disponibilité");

                switch (choix)
                {
                    case "Titre":
                        var nvTitre = await DisplayPromptAsync("Titre", "Nouveau titre :", livre.Titre);
                        if (!string.IsNullOrWhiteSpace(nvTitre))
                            livre.Titre = nvTitre;
                        break;

                    case "Prix":
                        var nvPrix = await DisplayPromptAsync("Prix", "Nouveau prix :", livre.PrixLocation.ToString());
                        if (decimal.TryParse(nvPrix, out var prix))
                            livre.PrixLocation = prix;
                        break;

                    case "Disponibilité":
                        bool dispo = await DisplayAlert("Disponibilité", "Disponible ?", "Oui", "Non");
                        livre.Disponible = dispo;
                        break;
                }

                await _db.SaveChangesAsync();
                await ChargerTout();
            }

            // =========================
            // AUTEUR
            // =========================
            else if (selection is AuteurView av)
            {
                var auteur = await _db.Auteurs.FindAsync(av.ID);
                if (auteur == null) return;

                string choix = await DisplayActionSheet("Modifier Auteur", "Annuler", null,
                    "Nom", "Pays", "Date naissance");

                switch (choix)
                {
                    case "Nom":
                        var nvNom = await DisplayPromptAsync("Nom", "Nouveau nom :", auteur.Nom);
                        if (!string.IsNullOrWhiteSpace(nvNom))
                            auteur.Nom = nvNom;
                        break;

                    case "Pays":
                        var nvPays = await DisplayPromptAsync("Pays", "Nouveau pays :", auteur.Pays);
                        if (!string.IsNullOrWhiteSpace(nvPays))
                            auteur.Pays = nvPays;
                        break;

                    case "Date naissance":
                        var nvDate = await DisplayPromptAsync("Date", "YYYY-MM-DD :", auteur.DateNaissance?.ToString("yyyy-MM-dd"));
                        if (DateTime.TryParse(nvDate, out var date))
                            auteur.DateNaissance = date;
                        break;
                }

                await _db.SaveChangesAsync();
                await ChargerTout();
            }

            // =========================
            // CATEGORIE
            // =========================
            else if (selection is CategorieView cv)
            {
                var cat = await _db.Categories.FindAsync(cv.ID);
                if (cat == null) return;

                var nvNom = await DisplayPromptAsync("Catégorie", "Nouveau nom :", cat.Nom);

                if (!string.IsNullOrWhiteSpace(nvNom))
                {
                    cat.Nom = nvNom;
                    await _db.SaveChangesAsync();
                    await ChargerTout();
                }
            }

            // =========================
            // EDITEUR (renommé ed)
            // =========================
            else if (selection is EditeurView ed)
            {
                var editeur = await _db.Editeurs.FindAsync(ed.ID);
                if (editeur == null) return;

                string choix = await DisplayActionSheet("Modifier Éditeur", "Annuler", null,
                    "Nom", "Adresse");

                switch (choix)
                {
                    case "Nom":
                        var nvNom = await DisplayPromptAsync("Nom", "Nouveau nom :", editeur.Nom);
                        if (!string.IsNullOrWhiteSpace(nvNom))
                            editeur.Nom = nvNom;
                        break;

                    case "Adresse":
                        var nvAdr = await DisplayPromptAsync("Adresse", "Nouvelle adresse :", editeur.Adresse);
                        if (!string.IsNullOrWhiteSpace(nvAdr))
                            editeur.Adresse = nvAdr;
                        break;
                }

                await _db.SaveChangesAsync();
                await ChargerTout();
            }

            // =========================
            // MEMBRE
            // =========================
            else if (selection is MembreView mv)
            {
                var m = await _db.Membres.FindAsync(mv.ID);
                if (m == null) return;

                string choix = await DisplayActionSheet("Modifier Membre", "Annuler", null,
                    "Nom", "Prénom", "Email");

                switch (choix)
                {
                    case "Nom":
                        var nvNom = await DisplayPromptAsync("Nom", "Nouveau nom :", m.Nom);
                        if (!string.IsNullOrWhiteSpace(nvNom))
                            m.Nom = nvNom;
                        break;

                    case "Prénom":
                        var nvPrenom = await DisplayPromptAsync("Prénom", "Nouveau prénom :", m.Prenom);
                        if (!string.IsNullOrWhiteSpace(nvPrenom))
                            m.Prenom = nvPrenom;
                        break;

                    case "Email":
                        var nvEmail = await DisplayPromptAsync("Email", "Nouvel email :", m.Email);
                        if (!string.IsNullOrWhiteSpace(nvEmail))
                            m.Email = nvEmail;
                        break;
                }

                await _db.SaveChangesAsync();
                await ChargerTout();
            }

            // =========================
            // FICHE DETAIL
            // =========================
            else if (selection is FicheView fv)
            {
                var fiche = await _db.FicheDetails.FindAsync(fv.ID);
                if (fiche == null) return;

                string choix = await DisplayActionSheet("Modifier Fiche", "Annuler", null,
                    "ISBN", "Pages", "Date", "Résumé");

                switch (choix)
                {
                    case "ISBN":
                        var nvISBN = await DisplayPromptAsync("ISBN", "Nouveau ISBN :", fiche.ISBN);
                        if (!string.IsNullOrWhiteSpace(nvISBN))
                            fiche.ISBN = nvISBN;
                        break;

                    case "Pages":
                        var nvPages = await DisplayPromptAsync("Pages", "Nombre :", fiche.NombrePages.ToString());
                        if (int.TryParse(nvPages, out var pages))
                            fiche.NombrePages = pages;
                        break;

                    case "Date":
                        var nvDate = await DisplayPromptAsync("Date", "YYYY-MM-DD :", fiche.DatePublication.ToString("yyyy-MM-dd"));
                        if (DateTime.TryParse(nvDate, out var date))
                            fiche.DatePublication = date;
                        break;

                    case "Résumé":
                        var nvResume = await DisplayPromptAsync("Résumé", "Nouveau résumé :", fiche.Resume);
                        if (!string.IsNullOrWhiteSpace(nvResume))
                            fiche.Resume = nvResume;
                        break;
                }

                await _db.SaveChangesAsync();
                await RefreshGestionUI("Fiche");
            }

            // =========================
            // EMPRUNT (corrigé + propre)
            // =========================
            else if (selection is EmpruntView em)
            {
                var emprunt = await _db.Emprunts
                    .Include(e => e.Membre)
                    .Include(e => e.Livre)
                    .FirstOrDefaultAsync(e => e.EmpruntId == em.ID);

                if (emprunt == null) return;

                HideAll();
                TabEmprunt.IsVisible = true;
                FormEmprunt.IsVisible = true;

                TexboxAffiche.Text = "MODIFIER EMPRUNT";

                cbMembre.SelectedItem = await _db.Membres.FindAsync(emprunt.MembreId);
                cbLivre.SelectedItem = await _db.Livres.FindAsync(emprunt.LivreId);
                dpRetourPrevue.Date = emprunt.DateRetourPrevue;

                FormEmprunt.BindingContext = emprunt;
            }

            await DisplayAlert("Succès", "Modification effectuée.", "OK");

            await RefreshGestionUI("Emprunt");

            if (_currentCollectionView != null)
                _currentCollectionView.SelectedItem = null;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erreur", ex.Message, "OK");
        }
    }

    private async void Supprimer_Clicked(object sender, EventArgs e)
    {
        var selection = _currentCollectionView?.SelectedItem;

        if (selection == null)
        {
            await DisplayAlert("Attention", "Veuillez sélectionner un élément à supprimer.", "OK");
            return;
        }

        bool confirmer = await DisplayAlert(
            "Confirmation",
            "Supprimer cet élément définitivement ?",
            "Oui",
            "Non"
        );

        if (!confirmer) return;

        try
        {
            // =========================
            // LIVRE
            // =========================
            if (selection is LivreView lv)
            {
                var item = await _db.Livres.FindAsync(lv.ID);
                if (item != null)
                    _db.Livres.Remove(item);
            }

            // =========================
            // AUTEUR
            // =========================
            else if (selection is AuteurView av)
            {
                var item = await _db.Auteurs.FindAsync(av.ID);
                if (item != null)
                    _db.Auteurs.Remove(item);
            }

            // =========================
            // EDITEUR
            // =========================
            else if (selection is EditeurView ed)
            {
                var item = await _db.Editeurs.FindAsync(ed.ID);
                if (item != null)
                    _db.Editeurs.Remove(item);
            }

            // =========================
            // MEMBRE
            // =========================
            else if (selection is MembreView mv)
            {
                var item = await _db.Membres.FindAsync(mv.ID);
                if (item != null)
                    _db.Membres.Remove(item);
            }

            // =========================
            // CATEGORIE
            // =========================
            else if (selection is CategorieView cv)
            {
                var item = await _db.Categories.FindAsync(cv.ID);
                if (item != null)
                    _db.Categories.Remove(item);
            }

            // =========================
            // FICHE DETAIL
            // =========================
            else if (selection is FicheView fv)
            {
                var item = await _db.FicheDetails.FindAsync(fv.ID);

                if (item != null)
                {
                    // détacher les livres liés pour éviter erreur FK
                    var livresLies = await _db.Livres
                        .Where(l => l.FicheDetailId == fv.ID)
                        .ToListAsync();

                    foreach (var l in livresLies)
                    {
                        l.FicheDetailId = 0;
                    }

                    await _db.SaveChangesAsync();
                    _db.FicheDetails.Remove(item);
                }
            }

            // =========================
            // EMPRUNT
            // =========================
            else if (selection is EmpruntView em)
            {
                var item = await _db.Emprunts.FindAsync(em.ID);
                if (item != null)
                {
                    // remettre le livre disponible si emprunt supprimé
                    var livre = await _db.Livres.FindAsync(item.LivreId);
                    if (livre != null)
                        livre.Disponible = true;

                    _db.Emprunts.Remove(item);
                }
            }

            await _db.SaveChangesAsync();

            await DisplayAlert("Succès", "Suppression effectuée avec succès.", "OK");

            await ChargerTout();

            if (_currentCollectionView != null)
                _currentCollectionView.SelectedItem = null;
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Erreur",
                "Impossible de supprimer : cet élément est lié à d'autres données.\n\n" + ex.Message,
                "OK"
            );
        }
    }

    //private async void Rechercher_Clicked(object sender, EventArgs e)
    //{
    //    string motCle = txtRecherche_.Text?.ToLower().Trim();

    //    // Si le champ est vide, on recharge tout pour réinitialiser la liste
    //    if (string.IsNullOrEmpty(motCle))
    //    {
    //        await ChargerTout();
    //        return;
    //    }

    //    try
    //    {
    //        // On filtre selon la CollectionView actuellement visible
    //        if (cvLivres.IsVisible)
    //        {
    //            var result = _db.Livres
    //                .Where(l => l.Titre.ToLower().Contains(motCle))
    //                .Select(l => new LivreView
    //                {
    //                    ID = l.LivresId,
    //                    Titre = l.Titre,
    //                    Disponible = l.Disponible
    //                }).ToList();
    //            cvLivres.ItemsSource = result;
    //        }
    //        else if (cvAuteurs.IsVisible)
    //        {
    //            var result = _db.Auteurs
    //                .Where(a => a.Nom.ToLower().Contains(motCle) || a.Pays.ToLower().Contains(motCle))
    //                .Select(a => new AuteurView
    //                {
    //                    ID = a.AuteursId,
    //                    Nom = a.Nom,
    //                    Pays = a.Pays
    //                }).ToList();
    //            cvAuteurs.ItemsSource = result;
    //        }
    //        else if (cvMembres.IsVisible)
    //        {
    //            var result = _db.Membres
    //                .Where(m => m.Nom.ToLower().Contains(motCle) || m.Email.ToLower().Contains(motCle))
    //                .Select(m => new MembreView
    //                {
    //                    ID = m.MembreId,
    //                    NomComplet = m.Prenom + " " + m.Nom,
    //                    Email = m.Email
    //                }).ToList();
    //            cvMembres.ItemsSource = result;
    //        }
    //        else if (cvEditeurs.IsVisible)
    //        {
    //            var result = _db.Editeurs
    //                .Where(ed => ed.Nom.ToLower().Contains(motCle))
    //                .Select(ed => new EditeurView
    //                {
    //                    ID = ed.EditeurId,
    //                    Nom = ed.Nom,
    //                    Adresse = ed.Adresse
    //                }).ToList();
    //            cvEditeurs.ItemsSource = result;
    //        }
    //        else if (cvFiches.IsVisible)
    //        {
    //            var result = _db.FicheDetails
    //                .Where(f => f.ISBN.Contains(motCle))
    //                .Select(f => new FicheView
    //                {
    //                    ID = (int)f.FicheDetailId,
    //                    ISBN = f.ISBN,
    //                    Pages = f.NombrePages
    //                }).ToList();
    //            cvFiches.ItemsSource = result;
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        await DisplayAlert("Erreur", "Erreur lors de la recherche : " + ex.Message, "OK");
    //    }
    //}

    private async void Rechercher_Clicked(object sender, EventArgs e)
    {
        // 1. Récupération du mot-clé
        string recherche = txtRecherche_.Text?.ToLower() ?? "";

        // 2. On s'assure que la ZoneGestion est visible
        ZoneGestion.IsVisible = true;
        FormAjout.IsVisible = false;
        TabEmprunt.IsVisible = false;
        NouveauMembre.IsVisible = false;
        Page_Acceuil.IsVisible = false;

        // 3. Logique de filtrage par onglet
        if (cvLivres.IsVisible)
        {
            SetHeader("ID", "Titre", "Auteur", "Disponibilité");
            cvLivres.ItemsSource = _db.Livres.ToList()
                .Where(l => l.Titre.ToLower().Contains(recherche))
                .ToList();
        }
        else if (cvAuteurs.IsVisible)
        {
            SetHeader("ID", "Nom Complet", "Pays");
            cvAuteurs.ItemsSource = _db.Auteurs.ToList()
                .Where(a => a.Nom.ToLower().Contains(recherche))
                .ToList();
        }
        else if (cvCategories.IsVisible)
        {
            SetHeader("ID", "Nom de la Catégorie");
            cvCategories.ItemsSource = _db.Categories.ToList()
                .Where(c => c.Nom.ToLower().Contains(recherche))
                .ToList();
        }
        else if (cvEditeurs.IsVisible)
        {
            SetHeader("Nom", "Adresse");
            cvEditeurs.ItemsSource = _db.Editeurs.ToList()
                .Where(ed => ed.Nom.ToLower().Contains(recherche))
                .ToList();
        }
        else if (cvFiches.IsVisible)
        {
            SetHeader("ISBN", "Pages", "Date Publi.", "Résumé");
            cvFiches.ItemsSource = _db.FicheDetails.ToList()
                .Where(f => f.ISBN.ToLower().Contains(recherche))
                .ToList();
        }
        else if (cvMembres.IsVisible)
        {
            SetHeader("ID", "Nom Complet", "Email", "Date Inscription");
            cvMembres.ItemsSource = _db.Membres.ToList()
                .Where(m => m.Nom.ToLower().Contains(recherche) || m.Prenom.ToLower().Contains(recherche))
                .ToList();
        }
    }

    // =====================================================
    //                      UTILITAIRES
    // =====================================================
    private void HideAll()
    {
        ZoneGestion.IsVisible = FormAjout.IsVisible = NouveauMembre.IsVisible =
        Page_Acceuil.IsVisible = TabEmprunt.IsVisible = false;
        cvLivres.IsVisible = cvMembres.IsVisible = cvAuteurs.IsVisible =
        cvCategories.IsVisible = cvEditeurs.IsVisible = cvFiches.IsVisible = cvEmprunts.IsVisible = false;
    }

    public void ChoixBoutton(string mode)
    {
        Ajouter.IsVisible = true;
        Modifier.IsVisible = Supprimer.IsVisible = (mode == "Gestion");
    }

    // ================================================================
    // ==================== FORMULAIRE EMPRUNTS =======================
    // ================================================================
    // 
    private void TabEmprunt_Clicked(object sender, EventArgs e)
    {
        HideAll(); // Cache les autres formulaires
        TabEmprunt.IsVisible = true;
        cvEmprunts.IsVisible = true;
        FormEmprunt.IsVisible = false;
        FormRetour.IsVisible = false;

        _currentCollectionView = cvEmprunts;
        TexboxAffiche.Text = "GESTION EMPRUNTS";
    }

    private async void AjouterEmprunt_Clicked(object sender, EventArgs e)
    {
        try
        {
            await DisplayAlert("DEBUG", "Début AjouterEmprunt", "OK");

            // =====================================================
            // 1. RÉCUPÉRATION SÉCURISÉE DES SELECTIONS
            // =====================================================

            var membreObj = cbMembre.SelectedItem;
            var livreObj = cbLivre.SelectedItem;

            await DisplayAlert("DEBUG TYPE",
                $"MembreType = {membreObj?.GetType().Name ?? "NULL"}\nLivreType = {livreObj?.GetType().Name ?? "NULL"}",
                "OK");

            var membre = membreObj as MembreView;
            var livre = livreObj as LivreView;

            await DisplayAlert("DEBUG",
                $"Étape 1 :\nMembre = {membre?.NomComplet ?? "NULL"}\nLivre = {livre?.Titre ?? "NULL"}",
                "OK");

            if (membre == null || livre == null)
            {
                await DisplayAlert(
                    "ERREUR",
                    "Sélection invalide : vérifie que tu as bien choisi un membre ET un livre",
                    "OK");

                return;
            }

            // =====================================================
            // 2. MODE MODIFICATION
            // =====================================================

            await DisplayAlert("DEBUG", $"Mode Edit ? {_isEditEmprunt}", "OK");

            if (_isEditEmprunt)
            {
                var empruntDb = await _db.Emprunts.FindAsync(_editEmpruntId);

                if (empruntDb == null)
                {
                    await DisplayAlert("ERREUR", "Emprunt introuvable", "OK");
                    return;
                }

                empruntDb.MembreId = membre.ID;
                empruntDb.LivreId = livre.ID;
                empruntDb.DateRetourPrevue = dpRetourPrevue.Date;

                _isEditEmprunt = false;
                _editEmpruntId = 0;
            }

            // =====================================================
            // 3. MODE AJOUT
            // =====================================================

            else
            {
                var existeDeja = await _db.Emprunts.AnyAsync(e =>
                    e.MembreId == membre.ID &&
                    e.LivreId == livre.ID &&
                    e.DateRetourEffective == null
                );

                await DisplayAlert("DEBUG",
                    $"Doublon ? {existeDeja}",
                    "OK");

                if (existeDeja)
                {
                    await DisplayAlert("STOP", "Cet emprunt existe déjà", "OK");
                    return;
                }

                var emprunt = new Emprunt
                {
                    MembreId = membre.ID,
                    LivreId = livre.ID,
                    DateEmprunt = DateTime.Now,
                    DateRetourPrevue = dpRetourPrevue.Date,
                    PrixTotal = 0
                };

                _db.Emprunts.Add(emprunt);

                await DisplayAlert("DEBUG", "Emprunt ajouté", "OK");
            }

            // =====================================================
            // 4. SAVE
            // =====================================================

            await _db.SaveChangesAsync();

            await DisplayAlert("SUCCESS", "Sauvegarde OK", "OK");

            // =====================================================
            // 5. REFRESH UI
            // =====================================================

            await ChargerTout();

            TabListeEmprunt_Clicked(null, null);
        }
        catch (Exception ex)
        {
            await DisplayAlert("EXCEPTION", ex.Message, "OK");
        }
    }

    private async void RetourEmprunt_Clicked(object sender, EventArgs e)
    {
        try
        {
            // 1. On récupère l'emprunt sélectionné dans le Picker de retour
            var selection = cbEmpruntRetour.SelectedItem as Emprunt;

            if (selection == null)
            {
                await DisplayAlert("Sélection vide", "Veuillez choisir l'emprunt à clôturer.", "OK");
                return;
            }

            // 2. Recherche de l'enregistrement en base de données
            var empruntDb = await _db.Emprunts.FindAsync(selection.EmpruntId);

            if (empruntDb != null)
            {
                // 3. Mise à jour de la date de retour effective (Nom exact dans votre classe)
                empruntDb.DateRetourEffective = DateTime.Now;

                // 4. Remise en disponibilité du livre
                var livreDb = await _db.Livres.FindAsync(empruntDb.LivreId);
                if (livreDb != null)
                {
                    livreDb.Disponible = true;
                }

                // 5. Sauvegarde des modifications
                await _db.SaveChangesAsync();

                await DisplayAlert("Succès", "Le livre a été retourné en bibliothèque.", "OK");

                // 6. Mise à jour des listes et retour à la vue principale
                await ChargerTout();
                TabListeEmprunt_Clicked(null, null);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erreur", "Impossible d'enregistrer le retour : " + ex.Message, "OK");
        }
    }


    // CRUD Methods (AjouterLivre_Clicked, etc.) : Gardez votre logique actuelle, 
    // elle est correcte. Assurez-vous juste d'appeler await ChargerTout() à la fin de chaque succès.

    // =====================================================
    // ==================== TOP MENU =======================
    // =====================================================
    private async void OnFichierButtonClicked(object sender, EventArgs e)
    {
        try
        {
            // On cache l'accueil dès interaction
            Page_Acceuil.IsVisible = false;

            string choix = await DisplayActionSheet(
                "Menu Fichier",
                "Annuler",
                null,
                "Nouveau Membre",
                "Ajouter (Formulaires)",
                "Location (Emprunts)",
                "Gestion (Livres)"
            );

            switch (choix)
            {
                // =========================
                // NOUVEAU MEMBRE
                // =========================
                case "Nouveau Membre":
                    HideAll();
                    NouveauMembre.IsVisible = true;

                    MenuBoutton.IsVisible = false;
                    TexboxAffiche.Text = "NOUVEAU MEMBRE";

                    ChoixBoutton("Ajouter");
                    break;

                // =========================
                // FORMULAIRES AJOUT
                // =========================
                case "Ajouter (Formulaires)":
                    HideAll();
                    FormAjout.IsVisible = true;

                    MenuBoutton.IsVisible = false;
                    TexboxAffiche.Text = "MODE AJOUT";

                    ChoixBoutton("Ajouter");

                    await SwitchTabAsync("Livre");
                    break;

                // =========================
                // EMPRUNTS
                // =========================
                case "Location (Emprunts)":
                    HideAll();

                    TabEmprunt.IsVisible = true;
                    cvEmprunts.IsVisible = true;

                    FormEmprunt.IsVisible = false;
                    FormRetour.IsVisible = false;

                    MenuBoutton.IsVisible = false;

                    _currentCollectionView = cvEmprunts;

                    SetHeader("ID", "Membre", "Livre", "Retour prévue", "Retour réel", "Pénalité");

                    TexboxAffiche.Text = "LISTE DES EMPRUNTS";

                    ChoixBoutton("Gestion");

                    await ChargerTout();
                    break;

                // =========================
                // GESTION LIVRES
                // =========================
                case "Gestion (Livres)":
                    HideAll();

                    ZoneGestion.IsVisible = true;
                    cvLivres.IsVisible = true;

                    _currentCollectionView = cvLivres;

                    SetHeader("ID", "Titre", "Auteur", "Disponibilité");

                    TexboxAffiche.Text = "GESTION LIVRES";

                    //  AFFICHER LE MENU DES BOUTONS
                    MenuBoutton.IsVisible = true;

                    //  CACHER LE LABEL "QUITTER" (ou accueil selon ton nom exact)
                    Page_Acceuil.IsVisible = false;

                    ChoixBoutton("Gestion");

                    await ChargerTout();
                    break;

                // =========================
                // ANNULATION
                // =========================
                default:
                    break;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erreur", ex.Message, "OK");
        }
    }

    // ===============================================================
    // ==================== GESTION DES BUTONS =======================
    // ===============================================================

    private async void AjouterLivre_Clicked(object sender, EventArgs e)
    {
        try
        {
            var auteur = cbAuteurLivre.SelectedItem as Auteur;
            var editeur = cbEditeurLivre.SelectedItem as Editeur;

            var livre = new Livre
            {
                Titre = txtTitre.Text,
                PrixLocation = decimal.TryParse(txtPrixLocation.Text, out var p) ? p : 0,
                Disponible = swDisponible.IsToggled,
                AuteursId = auteur?.AuteursId ?? 0,
                EditeurId = editeur?.EditeurId ?? 0,
                FicheDetailId = (cbFicheDetailLivre.SelectedItem as FicheDetail)?.FicheDetailId ?? 0
            };

            _db.Livres.Add(livre);
            await _db.SaveChangesAsync();

            // Ajout de la liaison catégorie si sélectionnée
            if (cbCategorieLivre.SelectedItem is Categorie cat)
            {
                _db.LivreCategories.Add(new LivreCategorie
                {
                    LivreId = livre.LivreId,
                    CategorieId = cat.CategorieId
                });
                await _db.SaveChangesAsync();
            }

            await ChargerTout();
            HideAll(); ZoneGestion.IsVisible = cvLivres.IsVisible = true;
        }
        catch (Exception ex) { await DisplayAlert("Erreur", ex.Message, "OK"); }
    }

    private async void AjouterAuteur_Clicked(object sender, EventArgs e)
    {
        var auteur = new Auteur
        {
            Nom = $"{txtAuteurPrenom.Text} {txtAuteurNom.Text}".Trim(),
            Pays = txtPays.Text,
            DateNaissance = dpDateNaissance.Date
        };
        _db.Auteurs.Add(auteur);
        await _db.SaveChangesAsync();
        await ChargerTout();
        HideAll(); ZoneGestion.IsVisible = cvAuteurs.IsVisible = true;
    }

    private async void AjouterEditeur_Clicked(object sender, EventArgs e)
    {
        var editeur = new Editeur { Nom = txtEditeurNom.Text, Adresse = txtEditeurAdresse.Text };
        _db.Editeurs.Add(editeur);
        await _db.SaveChangesAsync();
        await ChargerTout();
        HideAll(); ZoneGestion.IsVisible = cvEditeurs.IsVisible = true;
    }

    private async void AjouterFicheDetail_Clicked(object sender, EventArgs e)
    {
        var fiche = new FicheDetail
        {
            ISBN = txtISBN.Text,
            NombrePages = int.TryParse(txtPages.Text, out var p) ? p : 0,
            DatePublication = dpDatePublication.Date,
            Resume = txtResume.Text
        };
        _db.FicheDetails.Add(fiche);
        await _db.SaveChangesAsync();
        await ChargerTout();
        HideAll(); ZoneGestion.IsVisible = cvFiches.IsVisible = true;
    }

    private async void AjouterCategorie_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCategorie.Text)) return;
        _db.Categories.Add(new Categorie { Nom = txtCategorie.Text });
        await _db.SaveChangesAsync();
        await ChargerTout();
        HideAll(); ZoneGestion.IsVisible = cvCategories.IsVisible = true;
    }
    
    private async void AjouterMembre_Clicked(object sender, EventArgs e)
    {
        try
        {
            var membre = new Membre
            {
                Nom = txtMembreNom.Text,
                Prenom = txtMembrePrenom.Text,
                Email = txtMembreEmail.Text,
                MotDePasseHash = txtMotDePasse.Text, // Idéalement à hasher
                DateInscription = DateTime.Now
            };

            _db.Membres.Add(membre);
            await _db.SaveChangesAsync();
            await DisplayAlert("Succès", "Nouveau membre inscrit !", "OK");

            await ChargerTout();
            NouveauMembre.IsVisible = false;
            ZoneGestion.IsVisible = cvMembres.IsVisible = true;
        }
        catch (Exception ex) { await DisplayAlert("Erreur", ex.Message, "OK"); }
    }

    // ici je veux gérer la gestion d'affichage du Menu de Gauche

    private void SetHeader(params string[] titres)
    {
        HeaderGrid.Children.Clear();
        HeaderGrid.ColumnDefinitions.Clear();

        for (int i = 0; i < titres.Length; i++)
        {
            HeaderGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            var lbl = new Label
            {
                Text = titres[i],
                FontAttributes = FontAttributes.Bold,
                HorizontalTextAlignment = TextAlignment.Center
            };

            Grid.SetColumn(lbl, i);
            HeaderGrid.Children.Add(lbl);
        }
    }

    //private async Task ChargerEmpruntsPourRetour()
    //{
    //    cbEmpruntRetour.ItemsSource = await _db.Emprunts
    //        .Where(e => e.DateRetourEffective == null)
    //        .Include(e => e.Membre)
    //        .Include(e => e.Livre)
    //        .Select(e => new EmpruntRetourView
    //        {
    //            ID = e.EmpruntId,
    //            EmprunteurLivre = $"{e.Membre.Prenom} {e.Membre.Nom} — {e.Livre.Titre}"
    //        })
    //        .ToListAsync();

    //    cbEmpruntRetour.ItemDisplayBinding = new Binding("EmprunteurLivre");
    //}

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var collection = sender as CollectionView;

        if (collection?.SelectedItem == null)
            return;

        // 🔹 On mémorise quelle liste est active
        _currentCollectionView = collection;

        var selected = collection.SelectedItem;

        // 🔹 Feedback utilisateur (optionnel mais utile)
        if (selected is LivreView livre)
            TexboxAffiche.Text = $"Livre sélectionné : {livre.Titre}";
        else if (selected is AuteurView auteur)
            TexboxAffiche.Text = $"Auteur : {auteur.Nom}";
        else if (selected is CategorieView categorie)
            TexboxAffiche.Text = $"Catégorie : {categorie.Nom}";
        else if (selected is EditeurView editeur)
            TexboxAffiche.Text = $"Éditeur : {editeur.Nom}";
        else if (selected is EmpruntView emprunt)
            TexboxAffiche.Text = $"Emprunt : {emprunt.Membre}";
        else if (selected is FicheView fiche)
            TexboxAffiche.Text = $"Fiche : {fiche.ISBN}";
        else if (selected is MembreView membre)
            TexboxAffiche.Text = $"Membre : {membre.Email}";

        
        // collection.SelectedItem = null;
    }

    private async Task RefreshGestionUI(string type)
    {
        // 1. Réinitialiser UI globale
        MenuBoutton.IsVisible = true;
        Page_Acceuil.IsVisible = false;

        TexboxAffiche.Text = $"GESTION {type.ToUpper()}";

        // 2. Remettre les headers selon le type
        switch (type)
        {
            case "livres":
                SetHeader("ID", "Titre", "Auteur", "Disponibilité");
                ChoixBoutton("GestionLivres");
                break;

            case "auteurs":
                SetHeader("ID", "Nom", "Pays");
                ChoixBoutton("GestionAuteurs");
                break;

            case "categories":
                SetHeader("ID", "Nom");
                ChoixBoutton("GestionCategories");
                break;

            case "editeurs":
                SetHeader("ID", "Nom", "Adresse");
                ChoixBoutton("GestionEditeurs");
                break;

            case "membres":
                SetHeader("ID", "Nom", "Email");
                ChoixBoutton("GestionMembres");
                break;

            case "fiches":
                SetHeader("Livre", "ISBN", "Pages", "Date");
                ChoixBoutton("GestionFiches");
                break;

            case "emprunts":
                SetHeader("Membre", "Livre", "Retour prévu");
                ChoixBoutton("GestionEmprunts");
                break;
        }

        // 3. Reload data
        await ChargerTout();

        // 4. Reset sélection UI
        if (_currentCollectionView != null)
            _currentCollectionView.SelectedItem = null;
    }

}