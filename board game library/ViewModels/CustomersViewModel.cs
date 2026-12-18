using board_game_library.Data;
using board_game_library.Models;
using board_game_library.ViewModels.Abstract;
using Microsoft.EntityFrameworkCore;

namespace board_game_library.ViewModels;

public class CustomersViewModel : CollectionViewModel<Customer>
{
    public CustomersViewModel(BoardGameLibraryDbContext context)
        : base(context)
    {
    }

    public override Task<List<Customer>> GetItemsAsync()
    {
        return Context.Customers
            .AsNoTracking()
            .OrderBy(customer => customer.LastName)
            .ThenBy(customer => customer.FirstName)
            .ToListAsync();
    }
}