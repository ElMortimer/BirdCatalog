using BirdCatalog.Data.Entities;
using BirdCatalog.Data.Services;

namespace BirdCatalog.Pages.Admin;

public partial class AddEditBirdPopup : ContentView
{
    private readonly BirdService birdService = new();
    private Bird? editingBird;

    public event EventHandler? Closed;
    public event EventHandler? Saved;

    public AddEditBirdPopup()
    {
        InitializeComponent();
    }

    public async Task LoadBird(Bird bird)
    {
        editingBird = bird;

        PopupTitle.Text = "Edit Bird";
        SaveButton.Text = "Update";

        CommonNameEntry.Text = bird.CommonName;
        ScientificNameEntry.Text = bird.ScientificName;
        DescriptionEditor.Text = bird.Description;
        ImageUrlEntry.Text = bird.ImageUrl;

    }

    public async Task PrepareForCreate()
    {
        editingBird = null;

        PopupTitle.Text = "Add Bird";
        SaveButton.Text = "Save";

        CommonNameEntry.Text = "";
        ScientificNameEntry.Text = "";
        DescriptionEditor.Text = "";
        ImageUrlEntry.Text = "";

    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        var name = CommonNameEntry.Text?.Trim() ?? "";
        var sci = ScientificNameEntry.Text?.Trim() ?? "";
        var desc = DescriptionEditor.Text?.Trim() ?? "";
        var img = ImageUrlEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            ErrorLabel.Text = "Common name required";
            ErrorLabel.IsVisible = true;
            return;
        }

        if (editingBird == null)
        {
            await birdService.CreateBirdAsync(name, sci, desc, img);
        }
        else
        {
            await birdService.UpdateBirdAsync(editingBird.Id.Value, name, sci, desc, img);
        }

        Saved?.Invoke(this, EventArgs.Empty);
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Closed?.Invoke(this, EventArgs.Empty);
    }
}