using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SpendWiseApp.Data;
using SpendWiseApp.Services;

namespace SpendWiseApp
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
                });
            builder.Services.AddMauiBlazorWebView();

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "spendwise.db");
            builder.Services.AddDbContextFactory<AppDBContext>(options => options.UseSqlite($"Filename={dbPath}"));

            builder.Services.AddScoped<TransactionService>();
            builder.Services.AddScoped<CategoryService>();
            builder.Services.AddScoped<BudgetService>();
            builder.Services.AddScoped<ReportService>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif
            var app = builder.Build();

            var dbFactory = app.Services.GetRequiredService<IDbContextFactory<AppDBContext>>();
            using (var context = dbFactory.CreateDbContext())
            {
                context.Database.MigrateAsync();
            }

            return app;

        }
    }
}
