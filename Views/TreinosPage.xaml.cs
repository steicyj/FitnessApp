using FitnessApp.Models;
using FitnessApp.ViewModels;

namespace FitnessApp.Views;

public partial class TreinosPage : ContentPage
{
    private readonly TreinosViewModel _vm;

    public TreinosPage(TreinosViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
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

    private async void OnNovoTreinoClicked(object? sender, EventArgs e)
    {
        await SalvarTreinoAsync(new Treino());
    }

    private async void OnAbrirClicked(object? sender, EventArgs e)
    {
        var treino = (Treino)((Button)sender!).BindingContext;
        var exerciciosVm = new ExerciciosViewModel(App.Db, treino);
        await Navigation.PushAsync(new ExerciciosPage(exerciciosVm));
    }

    private async void OnEditarClicked(object? sender, EventArgs e)
    {
        var treino = (Treino)((Button)sender!).BindingContext;
        await SalvarTreinoAsync(treino);
    }

    private async void OnExcluirClicked(object? sender, EventArgs e)
    {
        var treino = (Treino)((Button)sender!).BindingContext;
        bool confirmar = await DisplayAlert("Excluir treino",
            $"Deseja excluir '{treino.Nome}' e todos os seus exercícios?", "Sim", "Não");

        if (confirmar)
            await _vm.ExcluirAsync(treino);
    }

    private async Task SalvarTreinoAsync(Treino treino)
    {
        string? nome = await DisplayPromptAsync(
            treino.Id == 0 ? "Novo treino" : "Editar treino",
            "Nome do treino (ex.: Treino A - Peito e Tríceps):",
            accept: "Salvar",
            cancel: "Cancelar",
            maxLength: 60,
            initialValue: treino.Nome);

        if (string.IsNullOrWhiteSpace(nome))
            return;

        treino.Nome = nome.Trim();
        await _vm.SalvarAsync(treino);
    }
}
