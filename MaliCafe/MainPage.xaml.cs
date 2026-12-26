namespace MaliCafe
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        public MainPage()
        {
            InitializeComponent();
        }

        //private void OnConfirmClicked(object? sender, EventArgs e)
        //{
        //    var cups = (int)Math.Round(CupSlider.Value);
        //    ResultLabel.Text = $"คุณ {NameEntry.Text} สั่ง {cups} เเก้ว";
        //}

        bool isChangingTheme;

        private async void OnShopPressed(object? sender, EventArgs e)
            => await ShopCard.ScaleToAsync(0.97, 80, Easing.CubicOut);

        private async void OnShopReleased(object? sender, EventArgs e)
            => await ShopCard.ScaleToAsync(1, 150, Easing.CubicOut);

        private async void OnMenuClicked(object? sender, EventArgs e)
            => await Shell.Current.GoToAsync(nameof(MenuPage));

        private async void OnChange_Theme(object? sender, EventArgs e)
        {
            var app = Application.Current;
            if (app is null || isChangingTheme) return;
            isChangingTheme = true;

            // จางออก > สลับธีม > จางเข้า
            await Task.WhenAll(
                ShopButton.FadeToAsync(0, 150),
                ThemeBadge.FadeToAsync(0, 150));

            app.UserAppTheme = app.RequestedTheme == AppTheme.Light ? AppTheme.Dark : AppTheme.Light;

            await Task.WhenAll(
                ShopButton.FadeToAsync(1, 300),
                ThemeBadge.FadeToAsync(1, 300));

            isChangingTheme = false;
        }
    }
}
