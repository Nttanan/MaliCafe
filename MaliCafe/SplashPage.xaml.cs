namespace MaliCafe;

public partial class SplashPage : ContentPage
{
    // ความยาวของ splash_jasmine.gif โดยประมาณ
    static readonly TimeSpan Duration = TimeSpan.FromSeconds(3);

    bool started;

    public SplashPage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    async void OnLoaded(object? sender, EventArgs e)
    {
        if (started) return;
        started = true;

        SplashImage.IsAnimationPlaying = true;
        await Task.Delay(Duration);

        if (Window is not null)
            Window.Page = new AppShell();
    }
}
