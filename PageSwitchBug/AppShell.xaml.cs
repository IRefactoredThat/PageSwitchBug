namespace PageSwitchBug;

public partial class AppShell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("second", typeof(SecondPage));
    }
}