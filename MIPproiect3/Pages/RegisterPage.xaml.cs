using BirdCatalog.Data.Services;
using System.Diagnostics;

namespace BirdCatalog.Pages;

public partial class RegisterPage : ContentPage
{
    private readonly UserService userService = new();

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        ErrorFrame.IsVisible = false;

        string username = UsernameEntry.Text?.Trim() ?? "";
        string fullName = FullNameEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";
        string confirmPassword = ConfirmPasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(username))
        {
            ShowError("Username is required");
            return;
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            ShowError("Full name is required");
            return;
        }

        if (password.Length < 6)
        {
            ShowError("Password must be at least 6 characters");
            return;
        }

        if (password != confirmPassword)
        {
            ShowError("Passwords do not match");
            return;
        }

        RegisterButton.IsEnabled = false;
        RegisterButton.Text = "Creating account...";

        try
        {
            Trace.WriteLine($"[Register] Creating user: {username}");
            await userService.CreateUserAsync(username, password, fullName, "User");

            await DisplayAlertAsync("Success", "Account created successfully!", "OK");
            await Shell.Current.GoToAsync("//LoginPage");
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"[Register] Error: {ex.Message}");
            ShowError(ex.Message);
        }
        finally
        {
            RegisterButton.IsEnabled = true;
            RegisterButton.Text = "Create Account";
        }
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorFrame.IsVisible = true;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//LoginPage");
    }
}