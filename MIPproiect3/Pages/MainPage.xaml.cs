using BirdCatalog.Data.Services;
using BirdCatalog.Pages;
using System.Diagnostics;

namespace BirdCatalog.Pages;

public partial class MainPage : ContentPage
{
    private BirdSightingService sightingService;
    private int currentUserId;
    private string currentUsername;
    private string currentUserRole;

    public MainPage()
    {
        InitializeComponent();
        sightingService = new BirdSightingService();

        Trace.WriteLine("[MainPage] Main page loaded");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        currentUserId = LoginPage.CurrentUserId;
        currentUsername = LoginPage.CurrentUsername;
        currentUserRole = LoginPage.CurrentUserRole;

        bool isAdmin = LoginPage.CurrentUserRole == "Admin";

        AdminSection.IsVisible = isAdmin;
        AdminButton.IsVisible = isAdmin;

        await LoadUserStats();
        await LoadRecentSightings();
    }

    private async Task LoadUserStats()
    {
        try
        {
            Trace.WriteLine($"[MainPage] Loading stats for user {currentUserId}");

            var totalBirds = await sightingService.GetTotalBirdsSeenAsync(currentUserId);
            var uniqueSpecies = await sightingService.GetUniqueSpeciesCountAsync(currentUserId);

            TotalSightingsLabel.Text = totalBirds.ToString();
            UniqueSpeciesLabel.Text = uniqueSpecies.ToString();
            StatsLabel.Text = $"{uniqueSpecies} species observed";

            Trace.WriteLine($"[MainPage] Stats loaded: {totalBirds} birds, {uniqueSpecies} species");
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"[MainPage] Error loading stats: {ex.Message}");
            StatsLabel.Text = "Unable to load stats";
        }
    }

    private async Task LoadRecentSightings()
    {
        try
        {
            Trace.WriteLine($"[MainPage] Loading recent sightings for user {currentUserId}");

            var sightings = await sightingService.GetUserSightingsAsync(currentUserId);
            var recentSightings = sightings.Take(3).ToList();

            RecentSightingsContainer.Clear();

            if (recentSightings.Count == 0)
            {
                RecentSightingsContainer.Add(new Label
                {
                    Text = "No sightings yet. Add your first one!",
                    TextColor = Color.FromArgb("#6B8B6B"),
                    FontSize = 14,
                    HorizontalOptions = LayoutOptions.Center,
                    Margin = new Thickness(0, 20)
                });
            }
            else
            {
                foreach (var sighting in recentSightings)
                {
                    var frame = new Frame
                    {
                        BackgroundColor = Color.FromArgb("#2F4A2F"),
                        CornerRadius = 10,
                        Padding = 12,
                        HasShadow = false,
                        BorderColor = Color.FromArgb("#3D5A3D")
                    };

                    var grid = new Grid
                    {
                        ColumnDefinitions =
                        {
                            new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                            new ColumnDefinition { Width = GridLength.Auto }
                        }
                    };

                    var infoStack = new VerticalStackLayout { Spacing = 3 };
                    infoStack.Add(new Label
                    {
                        Text = sighting.Bird.CommonName,
                        TextColor = Colors.White,
                        FontSize = 16,
                        FontAttributes = FontAttributes.Bold
                    });
                    infoStack.Add(new Label
                    {
                        Text = $"{sighting.Location} • {sighting.SightingDate:MMM dd, yyyy}",
                        TextColor = Color.FromArgb("#A5BFA5"),
                        FontSize = 12
                    });

                    var countLabel = new Label
                    {
                        Text = $"{sighting.Count}x",
                        TextColor = Color.FromArgb("#4CAF50"),
                        FontSize = 18,
                        FontAttributes = FontAttributes.Bold,
                        VerticalOptions = LayoutOptions.Center
                    };

                    grid.Add(infoStack, 0, 0);
                    grid.Add(countLabel, 1, 0);

                    frame.Content = grid;
                    RecentSightingsContainer.Add(frame);
                }
            }

            Trace.WriteLine($"[MainPage] Loaded {recentSightings.Count} recent sightings");
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"[MainPage] Error loading recent sightings: {ex.Message}");
        }
    }

    private async Task LoadSightings()
    {
        try
        {
            Trace.WriteLine("[MainPage] Loading sightings...");

            var sightings = await sightingService.GetUserSightingsAsync(currentUserId);

            //SightingsCollection.ItemsSource = sightings;

            Trace.WriteLine($"[MainPage] Loaded {sightings.Count} sightings");

            //EmptyStateLabel.IsVisible = sightings.Count == 0;
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"[MainPage] Error loading sightings: {ex.Message}");
            await DisplayAlertAsync("Error", "Failed to load sightings", "OK");
        }
    }

    private void OnAddSightingClicked(object sender, EventArgs e)
    {
        var popup = new AddSightingPopup(currentUserId);

        popup.Closed += (s, _) => PopupContainer.IsVisible = false;
        popup.Saved += async (s, _) =>
        {
            PopupContainer.IsVisible = false;
            await LoadSightings();
        };

        PopupContainer.Children.Clear();
        PopupContainer.Children.Add(popup);
        PopupContainer.IsVisible = true;
    }


    private async void OnMySightingsClicked(object sender, EventArgs e)
    {
        Trace.WriteLine("[MainPage] My sightings clicked");
        await Shell.Current.GoToAsync("//MySightingsPage");
    }

    private async void OnBrowseBirdsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//BrowseBirdsPage");
    }


    private async void OnStatisticsClicked(object sender, EventArgs e)
    {
        Trace.WriteLine("[MainPage] Statistics clicked");
        await Shell.Current.GoToAsync("//StatisticsPage");
    }

    private async void OnManageBirdsClicked(object sender, EventArgs e)
    {
        Trace.WriteLine("[MainPage] Manage birds clicked (Admin)");
        await DisplayAlertAsync("Admin", "Bird management coming soon!", "OK");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        Trace.WriteLine($"[MainPage] User {currentUsername} logging out");

        LoginPage.CurrentUserId = 0;
        LoginPage.CurrentUsername = "";
        LoginPage.CurrentUserRole = "";

        await Shell.Current.GoToAsync("//LoginPage");
    }

    private async void OnAdminToolsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AdminDashboardPage");
    }

}