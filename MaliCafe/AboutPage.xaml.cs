namespace MaliCafe;

public partial class AboutPage : ContentPage
{
    const string Hours = "ทุกวัน 08:00 - 18:00 น.";
    const string Address = "ใส่ที่อยู่ร้านตรงนี้";
    const string Phone = "000-000-0000";

    public AboutPage()
    {
        InitializeComponent();
        HoursLabel.Text = Hours;
        AddressLabel.Text = Address;
        PhoneLabel.Text = Phone;
    }

    async void OnCallClicked(object? sender, EventArgs e)
        => await OpenAsync($"tel:{Phone}");

    async void OnMapClicked(object? sender, EventArgs e)
        => await OpenAsync($"https://www.google.com/maps/search/?api=1&query={Uri.EscapeDataString(Address)}");

    async Task OpenAsync(string uri)
    {
        try
        {
            await Launcher.Default.OpenAsync(uri);
        }
        catch (Exception)
        {
            await DisplayAlertAsync("เปิดไม่ได้", "เครื่องนี้ไม่มีแอปที่รองรับ", "ตกลง");
        }
    }
}
