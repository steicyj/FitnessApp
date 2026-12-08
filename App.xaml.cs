using FitnessApp.Services;
using FitnessApp.ViewModels;
using FitnessApp.Views;
using Microsoft.Maui.Storage;

namespace FitnessApp;

public partial class App : Application
{
    public static DatabaseService Db { get; } = new DatabaseService();

    public static bool ModoEscuro { get; private set; }

    private static readonly Dictionary<string, Color> Claro = new()
    {
        ["Fundo"] = Color.FromArgb("#FAF5FF"),
        ["Superficie"] = Color.FromArgb("#FFFFFF"),
        ["CorPrimaria"] = Color.FromArgb("#7B1FA2"),
        ["CorSecundaria"] = Color.FromArgb("#6A1B9A"),
        ["Texto"] = Color.FromArgb("#2D1B3D"),
        ["TextoSecundario"] = Color.FromArgb("#6A4C7A"),
        ["TextoSobreCor"] = Color.FromArgb("#FFFFFF"),
    };

    private static readonly Dictionary<string, Color> Escuro = new()
    {
        ["Fundo"] = Color.FromArgb("#0F0B14"),
        ["Superficie"] = Color.FromArgb("#3B2D4D"),
        ["CorPrimaria"] = Color.FromArgb("#7E3FB0"),
        ["CorSecundaria"] = Color.FromArgb("#E1BEE7"),
        ["Texto"] = Color.FromArgb("#F5EEFA"),
        ["TextoSecundario"] = Color.FromArgb("#B9A8C9"),
        ["TextoSobreCor"] = Color.FromArgb("#FFFFFF"),
    };

    public App()
    {
        InitializeComponent();
        AplicarTema(Preferences.Default.Get("modo_escuro", false));
    }

    public static void AplicarTema(bool escuro)
    {
        ModoEscuro = escuro;
        var app = Application.Current;
        if (app is null)
            return;

        foreach (var par in escuro ? Escuro : Claro)
            app.Resources[par.Key] = par.Value;

        app.UserAppTheme = escuro ? AppTheme.Dark : AppTheme.Light;
        Preferences.Default.Set("modo_escuro", escuro);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navegacao = new NavigationPage(new TreinosPage(new TreinosViewModel(Db)));
        navegacao.SetDynamicResource(NavigationPage.BarBackgroundColorProperty, "CorPrimaria");
        navegacao.SetDynamicResource(NavigationPage.BarTextColorProperty, "TextoSobreCor");
        return new Window(navegacao);
    }
}
