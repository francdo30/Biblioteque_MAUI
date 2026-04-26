using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UA3_ProgrammationBureau.Data;
using UA3_ProgrammationBureau.Services;
using UA3_ProgrammationBureau.Views;
using CommunityToolkit.Maui;

namespace UA3_ProgrammationBureau;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
        }).UseMauiCommunityToolkit();
        // =========================
        // DATABASE (CORRIGÉ MAUI)
        // =========================
        builder.Services.AddDbContextFactory<BibliothequeContext>(options => options.UseSqlServer("Server=DESKTOP-4863TDR;Database=GestionBibliotheque2;Trusted_Connection=True;TrustServerCertificate=True"));
        // =========================
        // SERVICES
        // =========================
        builder.Services.AddScoped<BibliothequeService>();
        // =========================
        // VIEWMODELS
        // =========================
        builder.Services.AddTransient<ViewModels.MainViewModel>();
        // =========================
        // ========== VIEWS ========
        // =========================
        builder.Services.AddTransient<MainPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}