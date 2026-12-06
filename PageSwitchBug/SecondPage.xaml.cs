namespace PageSwitchBug;

public class SecondPage : ContentPage
{
    public SecondPage()
    {
        Title = "Second";
        this.SetAppThemeColor(BackgroundColorProperty,
            Color.FromArgb("#4FC3F7"), Color.FromArgb("#01579B"));
    }
}