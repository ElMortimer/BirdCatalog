using BirdCatalog.Data.Entities;
using BirdCatalog.Data.Services;
using BirdCatalog.Pages.Admin.Popups;

namespace BirdCatalog.Pages.Admin;

public partial class ManageUsersPage : ContentPage
{
    private readonly UserService userService = new();

    public ManageUsersPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadUsers();
    }

    private async Task LoadUsers()
    {
        UsersCollection.ItemsSource = await userService.GetAllUsersAsync();
    }

    private void ShowPopup(User? user)
    {
        var popup = new UserPopup();
        popup.LoadUser(user);

        popup.UserSaved += async (s, updatedUser) =>
        {
            PopupContainer.IsVisible = false;

            if (user == null)
            {
                await userService.CreateUserAsync(
                    updatedUser.Username,
                    updatedUser.PasswordHash,
                    updatedUser.FullName,
                    updatedUser.Role
                );
            }
            else
            {
                await userService.UpdateUserAsync(
                    updatedUser,
                    updatedUser.PasswordHash
                );
            }

            await LoadUsers();
        };

        popup.Cancelled += (s, e) =>
        {
            PopupContainer.IsVisible = false;
        };

        PopupContainer.Children.Clear();
        PopupContainer.Children.Add(popup);
        PopupContainer.IsVisible = true;
    }

    private void OnAddUserClicked(object sender, EventArgs e)
    {
        ShowPopup(null);
    }

    private void OnEditUserClicked(object sender, EventArgs e)
    {
        var user = (User)((Button)sender).CommandParameter;
        ShowPopup(user);
    }

    private async void OnDeleteUserClicked(object sender, EventArgs e)
    {
        var user = (User)((Button)sender).CommandParameter;

        if (user.Id == LoginPage.CurrentUserId)
        {
            await DisplayAlert("Error", "You cannot delete yourself.", "OK");
            return;
        }

        if (await DisplayAlert("Confirm", $"Delete '{user.Username}'?", "Yes", "No"))
        {
            await userService.DeleteUserAsync(user.Id);
            await LoadUsers();
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AdminDashboardPage");
    }
}