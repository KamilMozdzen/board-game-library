using System.Collections.ObjectModel;
using board_game_library.Data;

namespace board_game_library.ViewModels.Abstract;

public abstract class CollectionViewModel<T>
{
    protected readonly BoardGameLibraryDbContext Context;

    public ObservableCollection<T> Items { get; } = new();

    protected CollectionViewModel(BoardGameLibraryDbContext context)
    {
        Context = context;
    }

    public abstract Task<List<T>> GetItemsAsync();

    public async Task LoadAsync()
    {
        var items = await GetItemsAsync();

        Items.Clear();

        foreach (var item in items)
        {
            Items.Add(item);
        }
    }
}