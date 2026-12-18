using board_game_library.Data;
using board_game_library.Models;
using board_game_library.ViewModels.Abstract;
using Microsoft.EntityFrameworkCore;

namespace board_game_library.ViewModels;

public class EmployeesViewModel : CollectionViewModel<Employee>
{
    public EmployeesViewModel(BoardGameLibraryDbContext context)
        : base(context)
    {
    }

    public override Task<List<Employee>> GetItemsAsync()
    {
        return Context.Employees
            .AsNoTracking()
            .OrderBy(employee => employee.LastName)
            .ThenBy(employee => employee.FirstName)
            .ToListAsync();
    }
}