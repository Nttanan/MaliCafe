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
            => await OpenAsync(sender, nameof(MenuPage));

        private async void OnAboutClicked(object? sender, EventArgs e)
            => await OpenAsync(sender, nameof(AboutPage));

        private async void OnCartClicked(object? sender, EventArgs e)
            => await DisplayAlertAsync("ตะกร้า", "หน้านี้กำลังจะมาเร็ว ๆ นี้", "ตกลง");

        private async void OnStampClicked(object? sender, EventArgs e)
            => await DisplayAlertAsync("สะสมแต้ม", "หน้านี้กำลังจะมาเร็ว ๆ นี้", "ตกลง");

        bool isOpening;

        private async Task OpenAsync(object? sender, string route)
        {
            if (isOpening) return;
            isOpening = true;

            if (sender is View card)
            {
                await card.ScaleToAsync(0.95, 80, Easing.CubicOut);
                await card.ScaleToAsync(1, 80, Easing.CubicOut);
            }
            await Shell.Current.GoToAsync(route);

            isOpening = false;
        }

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
