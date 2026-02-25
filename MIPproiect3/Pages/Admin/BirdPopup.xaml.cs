using BirdCatalog.Data.Entities;

namespace BirdCatalog.Pages.Admin;

public partial class BirdPopup : ContentView
{
    public event EventHandler? Closed;

    public BirdPopup()
    {
        InitializeComponent();
    }

    public void LoadBird(Bird bird)
    {
        BirdNameLabel.Text = bird.CommonName;
        ScientificNameLabel.Text = bird.ScientificName;
        DescriptionLabel.Text = bird.Description;

        if (!string.IsNullOrWhiteSpace(bird.ImageUrl))
            BirdImage.Source = bird.ImageUrl;
        else
            BirdImage.Source = "bird_placeholder.png";
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
        Closed?.Invoke(this, EventArgs.Empty);
    }
}