using BirdCatalog.Data;
using BirdCatalog.Data.Services;
using System.Diagnostics;

namespace BirdCatalog;

public partial class AppShell : Shell
{
    private bool _initialized = false;

    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("LoginPage", typeof(Pages.LoginPage));
        Routing.RegisterRoute("RegisterPage", typeof(Pages.RegisterPage));
        Routing.RegisterRoute("MainPage", typeof(Pages.MainPage));
        Routing.RegisterRoute("SightingsPage", typeof(Pages.MySightingsPage));
        Routing.RegisterRoute("BirdsListPage", typeof(Pages.BrowseBirdsPage));

        Task.Run(async () =>
        {
            await Task.Delay(500);
            if (_initialized)
                return;
            _initialized = true;

            Trace.WriteLine("[AppShell] Starting database seed...");

            try
            {
                using (var db = new BirdDbContext())
                {
                    db.Database.EnsureCreated();
                }

                await UserSeeder.SeedAsync();

                var importer = new BirdImportService();
                await importer.ImportBirdsAsync();

                Trace.WriteLine("[AppShell] Database seed completed");
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"[AppShell] Seed error: {ex.Message}");
            }
        });
    }
}