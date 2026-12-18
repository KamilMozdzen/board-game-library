using board_game_library.ViewModels;

namespace board_game_library.Views;

public partial class CustomerView : ContentPage
{
    private readonly CustomersViewModel _viewModel;

    public CustomerView(CustomersViewModel viewModel)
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
                "Nie udało się pobrać klientów. Sprawdź połączenie z bazą danych.",
                "OK");
        }
    }
}