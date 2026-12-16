namespace GameCollection;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        var repository = new GameRepository();
        MainPage = new NavigationPage(new MainPage(repository))
        {
            BarBackgroundColor = Color.FromArgb("#172554"),
            BarTextColor = Colors.White
        };
    }
}
