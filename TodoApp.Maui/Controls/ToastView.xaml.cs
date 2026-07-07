namespace TodoApp.Maui.Controls;

public enum ToastType { Success, Error, Warning, Info }

public partial class ToastView : ContentView
{
    public ToastView() => InitializeComponent();

    public async void Show(string message, ToastType type = ToastType.Info, int durationMs = 2500)
    {
        ToastLabel.Text = message;
        ToastBorder.BackgroundColor = type switch
        {
            ToastType.Success => Color.FromArgb("#43A047"),
            ToastType.Error => Color.FromArgb("#E53935"),
            ToastType.Warning => Color.FromArgb("#FB8C00"),
            _ => Color.FromArgb("#323232")
        };

        this.Opacity = 0;
        this.TranslationY = -20;
        this.IsVisible = true;

        await Task.WhenAll(
            this.FadeToAsync(1, 200),
            this.TranslateToAsync(0, 0, 200, Easing.CubicOut));

        await Task.Delay(durationMs);

        await Task.WhenAll(
            this.FadeToAsync(0, 200),
            this.TranslateToAsync(0, -20, 200, Easing.CubicIn));

        this.IsVisible = false;
    }
}