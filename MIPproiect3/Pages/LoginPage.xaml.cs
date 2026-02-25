using System.Diagnostics;
using BirdCatalog.Data.Services;

namespace BirdCatalog.Pages;

public partial class LoginPage : ContentPage
{
    private UserService userService;
    public static int CurrentUserId { get; set; }
    public static string CurrentUsername { get; set; } = "";
    public static string CurrentUserRole { get; set; } = "";

    public LoginPage()
    {
        InitializeComponent();
        userService = new UserService();

        Trace.WriteLine("[LoginPage] Login page loaded");
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        Trace.WriteLine("[LoginPage] Login button clicked");

        var username = UsernameEntry.Text;
        var password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            ErrorLabel.Text = "Please enter username and password";
            ErrorFrame.IsVisible = true;
            Trace.WriteLine("[LoginPage] Validation failed - empty fields");
            return;
        }

        ErrorFrame.IsVisible = false;
        LoginButton.IsEnabled = false;
        LoginButton.Text = "Logging in...";

        try
        {
            var user = await userService.AuthenticateAsync(username, password);

            if (user != null)
            {
                Trace.WriteLine($"[LoginPage] Login successful for {username}");

                CurrentUserId = user.Id;
                CurrentUsername = user.Username;
                CurrentUserRole = user.Role;

                await Shell.Current.GoToAsync("///MainPage");
            }
            else
            {
                ErrorLabel.Text = "Invalid username or password";
                ErrorFrame.IsVisible = true;
                Trace.WriteLine($"[LoginPage] Login failed for {username}");
            }
        }
        catch (Exception ex)
        {
            ErrorLabel.Text = "An error occurred. Please try again.";
            ErrorFrame.IsVisible = true;
            Trace.WriteLine($"[LoginPage] Error: {ex.Message}");
            Console.WriteLine($"Login error: {ex.Message}");
        }
        finally
        {
            LoginButton.IsEnabled = true;
            LoginButton.Text = "Login";
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        Trace.WriteLine("[LoginPage] Register button clicked");
        await Shell.Current.GoToAsync("//RegisterPage");
    }
}