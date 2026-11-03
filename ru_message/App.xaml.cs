namespace ru_message;

public partial class App : Application
{
    public App()
    {
        InitializeComponent(); 
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new MainPage())
        {
            Title = "ru-message",
            Width = 1200,
            Height = 800
        };

        return window;
    }
}
