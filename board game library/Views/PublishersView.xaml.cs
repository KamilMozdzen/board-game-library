using board_game_library.ViewModels;

namespace board_game_library.Views;

public partial class PublishersView : ContentPage
{
    private readonly PublishersViewModel _viewModel;

    public PublishersView(PublishersViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await _viewModel.LoadAsync();
        }
        catch (Exception)
        {
            await DisplayAlertAsync(
                "Błąd",
                "Nie udało się pobrać wydawców. Sprawdź połączenie z bazą danych.",
                "OK");
        }
    }
}