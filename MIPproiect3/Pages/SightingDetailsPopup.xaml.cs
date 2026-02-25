using BirdCatalog.Data.Entities;
using BirdCatalog.Data.Services;

namespace BirdCatalog.Pages;

public partial class SightingDetailsPopup : ContentView
{
    private BirdSighting _sighting;
    private readonly BirdSightingService sightingService = new();

    public event EventHandler? Closed;
    public event EventHandler<BirdSighting>? EditRequested;
    public event EventHandler? Deleted;

    public SightingDetailsPopup(BirdSighting sighting)
    {
        InitializeComponent();
        _sighting = sighting;
        LoadData();
    }

    private void LoadData()
    {
        BirdNameLabel.Text = _sighting.Bird.CommonName;
        LocationLabel.Text = $"Location: {_sighting.Location}";
        DateLabel.Text = $"Date: {_sighting.SightingDate:dd MMM yyyy}";
        CountLabel.Text = $"{_sighting.Count} birds";
        NotesLabel.Text = string.IsNullOrWhiteSpace(_sighting.Notes) ? "No notes" : _sighting.Notes;

        if (!string.IsNullOrWhiteSpace(_sighting.Bird.ImageUrl))
            BirdImage.Source = _sighting.Bird.ImageUrl;
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
        Closed?.Invoke(this, EventArgs.Empty);
    }

    private void OnEditClicked(object sender, EventArgs e)
    {
        EditRequested?.Invoke(this, _sighting);
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        await sightingService.DeleteSightingAsync(_sighting.Id, _sighting.UserId);
        Deleted?.Invoke(this, EventArgs.Empty);
    }
}