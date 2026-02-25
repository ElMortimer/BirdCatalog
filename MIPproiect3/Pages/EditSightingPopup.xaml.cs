using BirdCatalog.Data.Entities;
using BirdCatalog.Data.Services;

namespace BirdCatalog.Pages;

public partial class EditSightingPopup : ContentView
{
    private BirdSighting _sighting;
    private readonly BirdService birdService = new();
    private readonly BirdSightingService sightingService = new();

    public event EventHandler? Saved;
    public event EventHandler? Closed;

    public EditSightingPopup(BirdSighting sighting)
    {
        InitializeComponent();
        _sighting = sighting;
        LoadData();
    }

    private async void LoadData()
    {
        var birds = await birdService.GetAllBirdsAsync();
        BirdPicker.ItemsSource = birds;
        BirdPicker.ItemDisplayBinding = new Binding("CommonName");

        BirdPicker.SelectedItem = birds.First(b => b.Id == _sighting.BirdId);
        LocationEntry.Text = _sighting.Location;
        NotesEditor.Text = _sighting.Notes;
        DatePicker.Date = _sighting.SightingDate;
        CountStepper.Value = _sighting.Count;
        CountLabel.Text = $"{_sighting.Count} birds";
    }

    private void OnCountChanged(object sender, ValueChangedEventArgs e)
    {
        CountLabel.Text = $"{(int)e.NewValue} birds";
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var selectedBird = (Bird)BirdPicker.SelectedItem;

        await sightingService.AddSightingAsync(
            _sighting.UserId,
            (int)selectedBird.Id,
            DatePicker.Date ?? DateTime.Now,
            LocationEntry.Text,
            NotesEditor.Text,
            (int)CountStepper.Value
        );

        Saved?.Invoke(this, EventArgs.Empty);
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Closed?.Invoke(this, EventArgs.Empty);
    }
}