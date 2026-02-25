namespace BirdCatalog.Pages.Admin;

public partial class AdminDashboardPage : ContentPage
{
    public AdminDashboardPage()
    {
        InitializeComponent();
    }

    private async void OnUsersClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ManageUsersPage");
    }

    private async void OnBirdsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ManageBirdsPage");
    }
}
