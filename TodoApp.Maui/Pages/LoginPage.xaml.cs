using TodoApp.Maui.Services;
using TodoApp.Maui.Controls;

namespace TodoApp.Maui.Pages;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _api = new();

    public LoginPage() => InitializeComponent();

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var username = txtUsername.Text?.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            Toast.Show("Username and password are required.", ToastType.Warning);
            return;
        }

        try
        {
            var result = await _api.LoginAsync(username, password);
            if (result == null)
            {
                Toast.Show("Invalid username or password.", ToastType.Error);
                return;
            }

            UserSession.UserID = result.UserID;
            UserSession.FullName = result.FullName;

            Toast.Show("Login successful.", ToastType.Success, 1200);
            await Task.Delay(400); // let the toast start before navigating
            await Navigation.PushAsync(new TaskListPage());
        }
        catch (Exception ex)
        {
            Toast.Show($"Could not reach the server: {ex.Message}", ToastType.Error);
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}