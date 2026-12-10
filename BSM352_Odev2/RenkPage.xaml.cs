namespace BSM352_Odev2;

public partial class RenkPage : ContentPage
{
    private readonly Random _random = new();
    private bool _guncelleniyor;

    public RenkPage()
    {
        InitializeComponent();
        RenkGuncelle();
    }

    private void RenkSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        if (_guncelleniyor)
            return;

        RenkGuncelle();
    }

    private void RenkGuncelle()
    {
        int r = Math.Clamp((int)Math.Round(RedSlider.Value), 0, 255);
        int g = Math.Clamp((int)Math.Round(GreenSlider.Value), 0, 255);
        int b = Math.Clamp((int)Math.Round(BlueSlider.Value), 0, 255);

        RedLabel.Text = r.ToString();
        GreenLabel.Text = g.ToString();
        BlueLabel.Text = b.ToString();

        string renk_kodu = $"#{r:X2}{g:X2}{b:X2}";
        RenkKoduLabel.Text = renk_kodu;

        this.BackgroundColor = Color.FromRgb(r, g, b);
    }

    private async void KopyalaButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            string renk_kodu = RenkKoduLabel.Text ?? "#000000";
            if (string.IsNullOrWhiteSpace(renk_kodu))
            {
                await DisplayAlertAsync("Uyarı", "Kopyalanacak renk kodu bulunamadı.", "Tamam");
                return;
            }

            await Clipboard.SetTextAsync(renk_kodu);
            await DisplayAlertAsync("Kopyalandı", $"{renk_kodu}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Hata", $"Kopyalama sırasında hata oluştu: {ex.Message}", "Tamam");
        }
    }

    private void RastgeleButton_Clicked(object sender, EventArgs e)
    {
        _guncelleniyor = true;
        try
        {
            RedSlider.Value = _random.Next(0, 256);
            GreenSlider.Value = _random.Next(0, 256);
            BlueSlider.Value = _random.Next(0, 256);
        }
        finally
        {
            _guncelleniyor = false;
        }

        RenkGuncelle();
    }
}