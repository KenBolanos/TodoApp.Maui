using TodoApp.Maui.Services;
using TodoApp.Maui.Models;
using TodoApp.Maui.Controls;

namespace TodoApp.Maui.Pages;

public partial class RegisterPage : ContentPage
{
    private readonly ApiService _api = new();

    public RegisterPage() => InitializeComponent();

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        var fullName = txtFullName.Text?.Trim();
        var username = txtUsername.Text?.Trim();
        var password = txtPassword.Text;
        var confirmPassword = txtConfirmPassword.Text;

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            Toast.Show("All fields are required.", ToastType.Warning);
            return;
        }

        if (password != confirmPassword)
        {
            Toast.Show("Passwords do not match.", ToastType.Warning);
            return;
        }

        try
        {
            var result = await _api.RegisterAsync(new RegisterRequest
            {
                FullName = fullName,
                Username = username,
                Password = password
            });

            if (result.Success)
            {
                Toast.Show("Registration successful.", ToastType.Success, 1500);
                await Task.Delay(600);
                await Navigation.PopAsync();
            }
            else
            {
                Toast.Show(result.Message, ToastType.Error);
            }
        }
        catch (Exception ex)
        {
            Toast.Show($"Could not reach the server: {ex.Message}", ToastType.Error);
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}