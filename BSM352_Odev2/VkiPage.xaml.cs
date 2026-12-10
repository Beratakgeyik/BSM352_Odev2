using System.Globalization;

namespace BSM352_Odev2;

public partial class VkiPage : ContentPage
{
    public VkiPage()
    {
        InitializeComponent();
        VkiHesaplaVeGuncelle();
    }

    private void DegerDegisti(object sender, ValueChangedEventArgs e)
    {
        VkiHesaplaVeGuncelle();
    }

    private void VkiHesaplaVeGuncelle()
    {
        double kilo = KiloSlider.Value;
        double boyCm = BoySlider.Value;

        KiloLabel.Text = $"{kilo:F1} kg";
        BoyLabel.Text = $"{boyCm:F1} cm";

        if (kilo <= 0 || boyCm <= 0)
        {
            VkiDegerLabel.Text = "VKİ: -";
            VkiKategoriLabel.Text = "Geçersiz değer";
            return;
        }

        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        VkiDegerLabel.Text = $"VKİ: {vki.ToString("F2", CultureInfo.InvariantCulture)}";
        VkiKategoriLabel.Text = KategoriBelirle(vki);
    }

    private static string KategoriBelirle(double vki)
    {
        if (vki < 16.0) return "İleri Düzeyde Zayıf";
        else if (vki < 17.0) return "Orta Düzeyde Zayıf";
        else if (vki < 18.5) return "Hafif Düzeyde Zayıf";
        else if (vki < 25.0) return "Normal Kilolu";
        else if (vki < 30.0) return "Hafif Şiman / Fazla Kilolu";
        else if (vki < 35.0) return "1. Derecede Obez";
        else if (vki <= 40.0) return "2. Derecede Obez";
        else return "3. Derecede Obez / Morbid Obez";
    }
}