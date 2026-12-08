using FitnessApp.Models;
using FitnessApp.ViewModels;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Media;
using Microsoft.Maui.Storage;

namespace FitnessApp.Views;

public partial class ExerciciosPage : ContentPage
{
    private const string ChavePeso = "peso_kg";
    private readonly ExerciciosViewModel _vm;

    public ExerciciosPage(ExerciciosViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
        Title = vm.Treino.Nome;
        TemaItem.Text = App.ModoEscuro ? "Modo claro" : "Modo escuro";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CarregarAsync();
    }

    private void OnTemaClicked(object? sender, EventArgs e)
    {
        App.AplicarTema(!App.ModoEscuro);
        TemaItem.Text = App.ModoEscuro ? "Modo claro" : "Modo escuro";
    }

    // ----- Cronômetro -----

    private async void OnIniciarFinalizarClicked(object? sender, EventArgs e)
    {
        if (!_vm.TreinoEmAndamento)
        {
            _vm.IniciarTreino();
            IniciarItem.Text = "Finalizar treino";
            Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
            {
                TempoLabel.Text = $"Tempo: {Formatar(_vm.TempoDecorrido)}";
                return _vm.TreinoEmAndamento;
            });
        }
        else
        {
            var duracao = _vm.FinalizarTreino();
            IniciarItem.Text = "Iniciar treino";
            TempoLabel.Text = $"Tempo: {Formatar(duracao ?? TimeSpan.Zero)}";

            if (duracao is not null)
                await MostrarResultadoAsync(duracao.Value);
        }
    }

    private async Task MostrarResultadoAsync(TimeSpan duracao)
    {
        double peso = Preferences.Default.Get(ChavePeso, 0.0);

        if (peso <= 0)
        {
            string? pesoTxt = await DisplayPromptAsync(
                "Seu peso",
                "Informe seu peso em kg para estimar as calorias:",
                accept: "Salvar", cancel: "Cancelar",
                keyboard: Keyboard.Numeric,
                initialValue: "70");

            if (pesoTxt is null || !double.TryParse(pesoTxt, out peso) || peso <= 0)
            {
                await DisplayAlert("Treino finalizado",
                    $"Duração: {Formatar(duracao)}\n\nNão foi possível estimar as calorias sem o peso.", "OK");
                return;
            }

            Preferences.Default.Set(ChavePeso, peso);
        }

        int kcal = ExerciciosViewModel.EstimarKcal(duracao, peso);

        await DisplayAlert("Treino finalizado",
            $"Duração: {Formatar(duracao)}\nCalorias estimadas: {kcal} kcal\n\n" +
            "Estimativa baseada em treino de força (MET 5) x peso x tempo.",
            "OK");
    }

    private static string Formatar(TimeSpan t) => t.ToString(@"hh\:mm\:ss");

    // ----- Exercícios -----

    private async void OnNovoExercicioClicked(object? sender, EventArgs e)
    {
        var exercicio = new Exercicio();
        if (await PedirDadosAsync(exercicio))
            await _vm.SalvarAsync(exercicio);
    }

    private async void OnEditarExercicioClicked(object? sender, EventArgs e)
    {
        var exercicio = (Exercicio)((Button)sender!).BindingContext;
        if (await PedirDadosAsync(exercicio))
            await _vm.SalvarAsync(exercicio);
    }

    private async void OnExcluirExercicioClicked(object? sender, EventArgs e)
    {
        var exercicio = (Exercicio)((Button)sender!).BindingContext;
        bool confirmar = await DisplayAlert("Excluir exercício",
            $"Deseja excluir '{exercicio.Nome}'?", "Sim", "Não");

        if (confirmar)
            await _vm.ExcluirAsync(exercicio);
    }

    private async void OnMarcarSerieClicked(object? sender, EventArgs e)
    {
        var exercicio = (Exercicio)((Button)sender!).BindingContext;
        await _vm.MarcarSerieAsync(exercicio);
    }

    private async void OnReiniciarClicked(object? sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert("Reiniciar treino",
            "Zerar o progresso de todas as séries?", "Sim", "Não");

        if (confirmar)
            await _vm.ReiniciarAsync();
    }

    private async void OnFotoClicked(object? sender, EventArgs e)
    {
        var exercicio = (Exercicio)((Button)sender!).BindingContext;

        var foto = await MediaPicker.Default.PickPhotoAsync();
        if (foto is null)
            return;

        var destino = Path.Combine(FileSystem.AppDataDirectory,
            $"ex_{exercicio.Id}_{Guid.NewGuid():N}{Path.GetExtension(foto.FileName)}");

        using (var origem = await foto.OpenReadAsync())
        using (var saida = File.Create(destino))
        {
            await origem.CopyToAsync(saida);
        }

        await _vm.SalvarImagemAsync(exercicio, destino);
    }

    // ----- Vídeo de execução -----

    private async void OnVideoClicked(object? sender, EventArgs e)
    {
        var exercicio = (Exercicio)((Button)sender!).BindingContext;

        string[] opcoes = exercicio.TemVideo
            ? new[] { "Assistir", "Trocar por outro vídeo", "Trocar por link", "Remover vídeo" }
            : new[] { "Enviar vídeo do dispositivo", "Colar link do vídeo" };

        string? escolha = await DisplayActionSheet("Vídeo de execução", "Cancelar", null, opcoes);

        switch (escolha)
        {
            case "Assistir":
                await AssistirAsync(exercicio);
                break;

            case "Enviar vídeo do dispositivo":
            case "Trocar por outro vídeo":
                await EnviarVideoAsync(exercicio);
                break;

            case "Colar link do vídeo":
            case "Trocar por link":
                await ColarLinkAsync(exercicio);
                break;

            case "Remover vídeo":
                exercicio.VideoPath = null;
                exercicio.VideoUrl = null;
                await _vm.SalvarAsync(exercicio);
                break;
        }
    }

    private async Task EnviarVideoAsync(Exercicio exercicio)
    {
        var video = await MediaPicker.Default.PickVideoAsync();
        if (video is null)
            return;

        var destino = Path.Combine(FileSystem.AppDataDirectory,
            $"vid_{exercicio.Id}_{Guid.NewGuid():N}{Path.GetExtension(video.FileName)}");

        using (var origem = await video.OpenReadAsync())
        using (var saida = File.Create(destino))
        {
            await origem.CopyToAsync(saida);
        }

        exercicio.VideoPath = destino;
        exercicio.VideoUrl = null;
        await _vm.SalvarAsync(exercicio);
    }

    private async Task ColarLinkAsync(Exercicio exercicio)
    {
        string? url = await DisplayPromptAsync(
            "Link do vídeo",
            "Cole o link do vídeo (YouTube, Drive etc.):",
            accept: "Salvar", cancel: "Cancelar",
            keyboard: Keyboard.Url,
            initialValue: exercicio.VideoUrl ?? string.Empty);

        if (string.IsNullOrWhiteSpace(url))
            return;

        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out _))
        {
            await DisplayAlert("Atenção", "Esse link não parece válido.", "OK");
            return;
        }

        exercicio.VideoUrl = url.Trim();
        exercicio.VideoPath = null;
        await _vm.SalvarAsync(exercicio);
    }

    private async Task AssistirAsync(Exercicio exercicio)
    {
        try
        {
            if (!string.IsNullOrEmpty(exercicio.VideoPath) && File.Exists(exercicio.VideoPath))
            {
                await Launcher.Default.OpenAsync(
                    new OpenFileRequest("Vídeo do exercício", new ReadOnlyFile(exercicio.VideoPath)));
            }
            else if (!string.IsNullOrEmpty(exercicio.VideoUrl))
            {
                await Launcher.Default.OpenAsync(new Uri(exercicio.VideoUrl));
            }
            else
            {
                await DisplayAlert("Vídeo", "Nenhum vídeo cadastrado para este exercício.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Não foi possível abrir o vídeo", ex.Message, "OK");
        }
    }

    // ----- Formulário do exercício -----

    private async Task<bool> PedirDadosAsync(Exercicio exercicio)
    {
        string? nome = await DisplayPromptAsync(
            exercicio.Id == 0 ? "Novo exercício" : "Editar exercício",
            "Nome do exercício (ex.: Supino reto):",
            accept: "Próximo", cancel: "Cancelar",
            maxLength: 60, initialValue: exercicio.Nome);

        if (string.IsNullOrWhiteSpace(nome))
            return false;

        string? seriesTxt = await DisplayPromptAsync(
            "Séries", "Quantidade de séries:",
            accept: "Próximo", cancel: "Cancelar",
            keyboard: Keyboard.Numeric,
            initialValue: exercicio.Series > 0 ? exercicio.Series.ToString() : "3");

        if (seriesTxt is null)
            return false;

        string? repsTxt = await DisplayPromptAsync(
            "Repetições", "Repetições por série:",
            accept: "Salvar", cancel: "Cancelar",
            keyboard: Keyboard.Numeric,
            initialValue: exercicio.Repeticoes > 0 ? exercicio.Repeticoes.ToString() : "12");

        if (repsTxt is null)
            return false;

        if (!int.TryParse(seriesTxt, out int series) || series <= 0 ||
            !int.TryParse(repsTxt, out int reps) || reps <= 0)
        {
            await DisplayAlert("Atenção", "Informe números maiores que zero.", "OK");
            return false;
        }

        exercicio.Nome = nome.Trim();
        exercicio.Series = series;
        exercicio.Repeticoes = reps;
        exercicio.SeriesConcluidas = Math.Min(exercicio.SeriesConcluidas, series);
        return true;
    }
}
