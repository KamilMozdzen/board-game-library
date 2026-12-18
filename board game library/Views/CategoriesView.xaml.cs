using board_game_library.ViewModels;

namespace board_game_library.Views;

public partial class CategoriesView : ContentPage
{
    private readonly CategoriesViewModel _viewModel;

    public CategoriesView(CategoriesViewModel viewModel)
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
                "Nie udało się pobrać kategorii. Sprawdź połączenie z bazą danych.",
                "OK");
        }
    }
}