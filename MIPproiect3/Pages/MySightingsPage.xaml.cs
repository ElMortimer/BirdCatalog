using BirdCatalog.Data.Entities;
using BirdCatalog.Data.Services;
using System.Diagnostics;

namespace BirdCatalog.Pages;

public partial class MySightingsPage : ContentPage
{
    private readonly BirdSightingService sightingService = new();
    private int currentUserId;

    public MySightingsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        currentUserId = LoginPage.CurrentUserId;
        await LoadSightings();
    }

    private async Task LoadSightings()
    {
        try
        {
            var sightings = await sightingService.GetUserSightingsAsync(currentUserId);

            SightingsCollection.ItemsSource = sightings;
            EmptyStateLabel.IsVisible = sightings.Count == 0;
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"[MySightingsPage] Error loading sightings: {ex.Message}");
        }
    }

    private void OnSightingTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not BirdSighting sighting)
            return;

        var popup = new SightingDetailsPopup(sighting);

        popup.Closed += (_, _) => PopupContainer.IsVisible = false;
        popup.Deleted += async (_, _) =>
        {
            PopupContainer.IsVisible = false;
            await LoadSightings();
        };
        popup.EditRequested += (_, sightingToEdit) =>
        {
            PopupContainer.Children.Clear();
            var editPopup = new EditSightingPopup(sightingToEdit);

            editPopup.Saved += async (_, _) =>
            {
                PopupContainer.IsVisible = false;
                await LoadSightings();
            };
            editPopup.Closed += (_, _) => PopupContainer.IsVisible = false;

            PopupContainer.Children.Add(editPopup);
            PopupContainer.IsVisible = true;
        };

        PopupContainer.Children.Clear();
        PopupContainer.Children.Add(popup);
        PopupContainer.IsVisible = true;
    }
}