namespace PageSwitchBug;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("second", typeof(SecondPage));
    }
}