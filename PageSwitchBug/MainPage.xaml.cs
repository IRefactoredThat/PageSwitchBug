namespace PageSwitchBug;

public partial class MainPage
{
    public MainPage() => InitializeComponent();

    private void OnToggleThemeClicked(object? sender, EventArgs e)
    {
        var app = Application.Current!;
        app.UserAppTheme = app.RequestedTheme == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark;
    }
}