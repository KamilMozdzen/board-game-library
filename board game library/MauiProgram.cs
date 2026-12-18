using Microsoft.Extensions.Logging;
using board_game_library.Data;
using Microsoft.EntityFrameworkCore;
using board_game_library.ViewModels;
using board_game_library.Views;

namespace board_game_library
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            var connectionString =
                "Server=localhost;Database=BoardGameLibrary;Trusted_Connection=True;TrustServerCertificate=True;";

            builder.Services.AddDbContext<BoardGameLibraryDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddTransient<CategoriesViewModel>();
            builder.Services.AddTransient<CategoriesView>();
            builder.Services.AddTransient<PublishersViewModel>();
            builder.Services.AddTransient<PublishersView>();
            builder.Services.AddTransient<CustomersViewModel>();
            builder.Services.AddTransient<CustomerView>();
            builder.Services.AddTransient<EmployeesViewModel>();
            builder.Services.AddTransient<EmployeesView>();
            return builder.Build();
        }
    }
}
