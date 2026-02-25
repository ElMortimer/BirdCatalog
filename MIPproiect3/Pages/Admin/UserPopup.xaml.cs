using BirdCatalog.Data.Entities;

namespace BirdCatalog.Pages.Admin.Popups;

public partial class UserPopup : ContentView
{
    public event EventHandler<User>? UserSaved;
    public event EventHandler? Cancelled;

    private User? editingUser;

    public UserPopup()
    {
        InitializeComponent();
        RolePicker.ItemsSource = new List<string> { "Admin", "User" };
    }

    public void LoadUser(User? user)
    {
        editingUser = user;

        if (user == null)
        {
            TitleLabel.Text = "Add User";
            UsernameEntry.Text = "";
            FullNameEntry.Text = "";
            PasswordEntry.Text = "";
            RolePicker.SelectedItem = "User";
        }
        else
        {
            TitleLabel.Text = "Edit User";
            UsernameEntry.Text = user.Username;
            FullNameEntry.Text = user.FullName;
            PasswordEntry.Text = "";
            RolePicker.SelectedItem = user.Role;
        }
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Cancelled?.Invoke(this, EventArgs.Empty);
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        var user = editingUser ?? new User();

        user.Username = UsernameEntry.Text?.Trim() ?? "";
        user.FullName = FullNameEntry.Text?.Trim() ?? "";
        user.Role = RolePicker.SelectedItem?.ToString() ?? "User";

        string password = PasswordEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(user.Username))
        {
            Application.Current.MainPage.DisplayAlert("Error", "Username is required", "OK");
            return;
        }

        user.PasswordHash = password;
        UserSaved?.Invoke(this, user);
    }
}