namespace LocationHeatmap;

public partial class AppShell : Shell
{
    public AppShell(MainPage mainPage)
    {
        InitializeComponent();

        // set the root page using DI-created MainPage
        Items.Add(new ShellContent
        {
            Title = "Heatmap",
            Content = mainPage
        });
    }
}