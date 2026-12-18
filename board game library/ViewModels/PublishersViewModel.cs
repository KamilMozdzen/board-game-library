using board_game_library.Data;
using board_game_library.Models;
using board_game_library.ViewModels.Abstract;
using Microsoft.EntityFrameworkCore;

namespace board_game_library.ViewModels;

public class PublishersViewModel : CollectionViewModel<Publisher>
{
    public PublishersViewModel(BoardGameLibraryDbContext context)
        : base(context)
    {
    }

    public override Task<List<Publisher>> GetItemsAsync()
    {
        return Context.Publishers
            .AsNoTracking()
            .OrderBy(publisher => publisher.Name)
            .ToListAsync();
    }
}