namespace AppHotel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Este é o botão do novo layout "Cálculo da Diária"
        // Ele vai levar para a tela "Sobre" que você já criou.
        private async void btnAvancar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Sobre());
        }
    }
}