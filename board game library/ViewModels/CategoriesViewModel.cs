using board_game_library.Data;
using board_game_library.Models;
using board_game_library.ViewModels.Abstract;
using Microsoft.EntityFrameworkCore;

namespace board_game_library.ViewModels;

public class CategoriesViewModel : CollectionViewModel<Category>
{
    public CategoriesViewModel(BoardGameLibraryDbContext context)
        : base(context)
    {
    }

    public override Task<List<Category>> GetItemsAsync()
    {
        return Context.Categories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .ToListAsync();
    }
}