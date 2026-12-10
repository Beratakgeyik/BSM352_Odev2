namespace BSM352_Odev2;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        if (string.IsNullOrWhiteSpace(AdSoyadLabel.Text))
        {
            AdSoyadLabel.Text = "Öğrenci Adı Soyadı";
        }
    }
}