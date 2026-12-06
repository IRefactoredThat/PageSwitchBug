using Microsoft.Maui.Controls.Shapes;

namespace PageSwitchBug;

public class SecondPage : ContentPage
{
    private const int ItemCount = 300; // set to 0 to test a trivial page

    public SecondPage()
    {
        Title = "Second";
        this.SetAppThemeColor(BackgroundColorProperty,
            Color.FromArgb("#4FC3F7"), Color.FromArgb("#01579B"));

        var stack = new VerticalStackLayout { Padding = 24, Spacing = 8 };
        stack.Add(new Button
        {
            Text = "Back",
            Command = new Command(async () => await Shell.Current.GoToAsync(".."))
        });

        for (var i = 0; i < ItemCount; i++)
        {
            stack.Add(new Border
            {
                Padding = 12,
                StrokeShape = new RoundRectangle { CornerRadius = 12 },
                Content = new Label { Text = $"Item {i}" }
            });
        }

        Content = new ScrollView { Content = stack };
    }
}