using BirdCatalog.Data.Entities;
using BirdCatalog.Data.Services;
using System.Diagnostics;

namespace BirdCatalog.Pages;

public partial class AddSightingPopup : ContentView
{
    private readonly BirdService birdService = new();
    private readonly BirdSightingService sightingService = new();
    private int userId;

    public event EventHandler? Closed;
    public event EventHandler? Saved;

    public AddSightingPopup(int currentUserId)
    {
        InitializeComponent();
        userId = currentUserId;
        DatePicker.Date = DateTime.Today;
        LoadBirds();
    }

    private async void LoadBirds()
    {
        try
        {
            var birds = await birdService.GetAllBirdsAsync();
            BirdPicker.ItemsSource = birds;
            BirdPicker.ItemDisplayBinding = new Binding("CommonName");
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"[AddSightingPopup] Error loading birds: {ex.Message}");
        }
    }

    private void OnCountChanged(object sender, ValueChangedEventArgs e)
    {
        int count = (int)e.NewValue;
        CountLabel.Text = count == 1 ? "1 bird" : $"{count} birds";
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        if (BirdPicker.SelectedItem is not Bird selectedBird)
        {
            ErrorLabel.Text = "Please select a bird";
            ErrorLabel.IsVisible = true;
            return;
        }

        var location = LocationEntry.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(location))
        {
            ErrorLabel.Text = "Location is required";
            ErrorLabel.IsVisible = true;
            return;
        }

        var notes = NotesEditor.Text?.Trim() ?? "";
        var date = DatePicker.Date ?? DateTime.Today;
        var count = (int)CountStepper.Value;

        try
        {
            await sightingService.AddSightingAsync(
                userId,
                selectedBird.Id!.Value,
                date,
                location,
                notes,
                count
            );

            Saved?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = $"Failed to save: {ex.Message}";
            ErrorLabel.IsVisible = true;
        }
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Closed?.Invoke(this, EventArgs.Empty);
    }
}