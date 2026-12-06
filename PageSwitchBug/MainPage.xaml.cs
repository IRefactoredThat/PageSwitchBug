namespace PageSwitchBug;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();

    private async void OnPushClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("second");

    private void OnToggleThemeClicked(object? sender, EventArgs e)
    {
        var app = Application.Current!;
        app.UserAppTheme = app.RequestedTheme == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark;
    }
}