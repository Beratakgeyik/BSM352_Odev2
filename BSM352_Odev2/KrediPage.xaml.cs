using System.Globalization;

namespace BSM352_Odev2;

public partial class KrediPage : ContentPage
{
    public KrediPage()
    {
        InitializeComponent();
        KrediTuruPicker.SelectedIndex = 0;
        VadeLabel.Text = $"{(int)VadeSlider.Value} Ay";
    }

    private void VadeSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        int vade = (int)Math.Round(e.NewValue);
        VadeSlider.Value = vade;
        VadeLabel.Text = $"{vade} Ay";
    }

    private async void HesaplaButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (KrediTuruPicker.SelectedIndex < 0 || KrediTuruPicker.SelectedItem is null)
            {
                await DisplayAlertAsync("Eksik Bilgi", "Lütfen bir kredi türü seçiniz.", "Tamam");
                return;
            }

            string secilenTur = KrediTuruPicker.SelectedItem.ToString()!;

     
            string tutarMetni = (TutarEntry.Text ?? string.Empty).Trim().Replace(',', '.');
            if (!double.TryParse(tutarMetni, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar) || tutar <= 0)
            {
                await DisplayAlertAsync("Hatalı Tutar", "Lütfen 0'dan büyük geçerli bir kredi tutarı giriniz.", "Tamam");
                return;
            }

            string faizMetni = (FaizEntry.Text ?? string.Empty).Trim().Replace(',', '.');
            if (!double.TryParse(faizMetni, NumberStyles.Any, CultureInfo.InvariantCulture, out double yillikFaiz) || yillikFaiz <= 0)
            {
                await DisplayAlertAsync("Hatalı Faiz", "Lütfen 0'dan büyük geçerli bir faiz oranı giriniz.", "Tamam");
                return;
            }

            int vade = (int)Math.Round(VadeSlider.Value);
            if (vade < 1)
            {
                await DisplayAlertAsync("Hatalı Vade", "Vade en az 1 ay olmalıdır.", "Tamam");
                return;
            }

            double kkdf = 0.0;
            double bsmv = 0.0;

            switch (secilenTur)
            {
                case "İhtiyaç Kredisi":
                    kkdf = 0.15;
                    bsmv = 0.10;
                    break;
                case "Konut Kredisi":
                    kkdf = 0.0;
                    bsmv = 0.0;
                    break;
                case "Taşıt Kredisi":
                    kkdf = 0.15;
                    bsmv = 0.05;
                    break;
                case "Ticari Kredisi":
                    kkdf = 0.0;
                    bsmv = 0.05;
                    break;
            }

            double oran = yillikFaiz / 12.0;
            double brutFaiz = ((oran + (oran * bsmv) + (oran * kkdf)) / 100.0);
            double carpan = Math.Pow(1.0 + brutFaiz, vade);
            double taksit = ((carpan * brutFaiz) / (carpan - 1.0)) * tutar;
            double toplam = taksit * vade;
            double toplamFaiz = toplam - tutar;

            CultureInfo tr = new CultureInfo("tr-TR");
            AylikTaksitLabel.Text = $"Aylık Taksit: {taksit.ToString("N2", tr)} TL";
            ToplamOdemeLabel.Text = $"Toplam Ödeme: {toplam.ToString("N2", tr)} TL";
            ToplamFaizLabel.Text = $"Toplam Faiz: {toplamFaiz.ToString("N2", tr)} TL";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Hata", $"İşlem sırasında hata oluştu: {ex.Message}", "Tamam");
        }
    }
}