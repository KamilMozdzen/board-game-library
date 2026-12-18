using board_game_library.ViewModels;

namespace board_game_library.Views;

public partial class EmployeesView : ContentPage
{
    private readonly EmployeesViewModel _viewModel;

    public EmployeesView(EmployeesViewModel viewModel)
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
                "Nie udało się pobrać pracowników. Sprawdź połączenie z bazą danych.",
                "OK");
        }
    }
}