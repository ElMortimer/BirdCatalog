using BirdCatalog.Data.Entities;
using BirdCatalog.Data.Services;
using BirdCatalog.Pages.Admin;
using System.Diagnostics;

namespace BirdCatalog.Pages;

public partial class BrowseBirdsPage : ContentPage
{
    private readonly BirdService birdService = new();
    private List<Bird> allBirds = new();

    public BrowseBirdsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            Trace.WriteLine("[BrowseBirdsPage] Loading birds...");

            await birdService.SeedFromJsonIfEmptyAsync();

            allBirds = await birdService.GetAllBirdsAsync();
            BirdsCollection.ItemsSource = allBirds;

            Trace.WriteLine($"[BrowseBirdsPage] Loaded {allBirds.Count} birds");
        }
        catch (Exception ex)
        {
            Trace.WriteLine("[BrowseBirdsPage] ERROR: " + ex);
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string query = e.NewTextValue?.ToLower() ?? "";

        var filtered = allBirds
            .Where(b =>
                b.CommonName.ToLower().Contains(query) ||
                b.ScientificName.ToLower().Contains(query))
            .ToList();

        BirdsCollection.ItemsSource = filtered;
    }

    private void OnBirdTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is Bird bird)
        {
            ShowBirdPopup(bird);
        }
    }


    private void ShowBirdPopup(Bird bird)
    {
        var popup = new BirdPopup();
        popup.LoadBird(bird);

        popup.Closed += (s, e) =>
        {
            PopupContainer.IsVisible = false;
            PopupContainer.Children.Clear();
        };

        PopupContainer.Children.Clear();
        PopupContainer.Children.Add(popup);
        PopupContainer.IsVisible = true;
    }

}