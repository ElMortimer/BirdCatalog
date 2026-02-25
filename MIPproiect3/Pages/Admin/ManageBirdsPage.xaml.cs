using BirdCatalog.Data.Services;
using BirdCatalog.Data.Entities;
using System.Diagnostics;

namespace BirdCatalog.Pages.Admin;

public partial class ManageBirdsPage : ContentPage
{
    private readonly BirdService birdService = new();

    public ManageBirdsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadBirds();
    }

    private async Task LoadBirds()
    {
        try
        {
            Trace.WriteLine("[AdminBirdsPage] Loading birds...");

            var birds = await birdService.GetAllBirdsAsync();
            BirdsCollection.ItemsSource = birds;

            Trace.WriteLine($"[AdminBirdsPage] Loaded {birds.Count} birds");
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"[AdminBirdsPage] Error: {ex.Message}");
            await DisplayAlertAsync("Error", "Failed to load birds", "OK");
        }
    }

    private async void OnAddBirdClicked(object sender, EventArgs e)
    {
        var popup = new AddEditBirdPopup();
        await popup.PrepareForCreate();

        popup.Closed += (s, _) => PopupContainer.IsVisible = false;
        popup.Saved += async (s, _) =>
        {
            PopupContainer.IsVisible = false;
            await LoadBirds();
        };

        PopupContainer.Children.Clear();
        PopupContainer.Children.Add(popup);
        PopupContainer.IsVisible = true;

    }

    private async void OnEditBirdClicked(object sender, EventArgs e)
    {
        {
            var bird = (Bird)((Button)sender).CommandParameter;

            var popup = new AddEditBirdPopup();
            await popup.LoadBird(bird);

            popup.Closed += (s, _) => PopupContainer.IsVisible = false;
            popup.Saved += async (s, _) =>
            {
                PopupContainer.IsVisible = false;
                await LoadBirds();
            };

            PopupContainer.Children.Clear();
            PopupContainer.Children.Add(popup);
            PopupContainer.IsVisible = true;

        }
    }

    private async void OnDeleteBirdClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var bird = (Bird)button.CommandParameter;

        Trace.WriteLine($"[AdminBirdsPage] Delete bird clicked: {bird.CommonName}");

        bool confirm = await DisplayAlertAsync(
            "Delete Bird",
            $"Are you sure you want to delete '{bird.CommonName}'?",
            "Delete",
            "Cancel"
        );

        if (confirm)
        {
            try
            {
                if (bird.Id.HasValue)
                {
                    await birdService.DeleteBirdAsync(bird.Id.Value);
                    await DisplayAlertAsync("Success", "Bird deleted successfully", "OK");
                    await LoadBirds();

                    Trace.WriteLine($"[AdminBirdsPage] Bird deleted: {bird.CommonName}");
                }
                else
                {
                    Trace.WriteLine($"[AdminBirdsPage] Delete error: Bird ID is null");
                    await DisplayAlertAsync("Error", "Failed to delete: Bird ID is null", "OK");
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"[AdminBirdsPage] Delete error: {ex.Message}");
                await DisplayAlertAsync("Error", $"Failed to delete: {ex.Message}", "OK");
            }
        }
    }

    private async void OnManageCategoriesClicked(object sender, EventArgs e)
    {
        Trace.WriteLine("[AdminBirdsPage] Manage categories clicked");
        await Shell.Current.GoToAsync("ManageCategoriesPage");
    }
}