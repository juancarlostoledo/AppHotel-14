using AppHotel.Models; // Necessário para encontrar a classe Quarto

namespace AppHotel
{
    public partial class MainPage : ContentPage
    {
        //
        // A PROPRIEDADE "PropriedadesApp" FOI REMOVIDA.
        // Já não precisamos dela, porque a ListaQuartos agora é "static" (global).
        //

        public MainPage()
        {
            InitializeComponent();

            // O Construtor deve apenas inicializar a página.
            // O código foi movido para OnAppearing() para corrigir o "crash" da tela roxa.
        }

        /*
         * Este é o método OnAppearing().
         * Este método é chamado AUTOMATICAMENTE (pelo .NET MAUI)
         * DEPOIS de a página estar 100% carregada e pronta.
        */
        protected override void OnAppearing()
        {
            base.OnAppearing();

            // ESTA É A CORREÇÃO IMPORTANTE:
            // Nós agora acedemos à ListaQuartos diretamente da classe App,
            // porque ela é "static". Isto evita o "crash" da conversão (casting).
            pckQuarto.ItemsSource = App.ListaQuartos;

            // Definir as Validações de Data
            dtpckCheckin.MinimumDate = DateTime.Now;
            dtpckCheckin.MaximumDate = DateTime.Now.AddMonths(1);
            dtpckCheckout.MinimumDate = DateTime.Now.AddDays(1);
            dtpckCheckout.MaximumDate = DateTime.Now.AddMonths(6);

            // Associar o evento (isto só precisa de ser feito uma vez)
            dtpckCheckin.DateSelected -= dtpckCheckin_DateSelected; // Remove
            dtpckCheckin.DateSelected += dtpckCheckin_DateSelected; // Adiciona
        }

        // Método do evento (a ? corrige o aviso CS8622)
        private void dtpckCheckin_DateSelected(object? sender, DateChangedEventArgs e)
        {
            dtpckCheckout.MinimumDate = dtpckCheckin.Date.AddDays(1);
            dtpckCheckout.MaximumDate = dtpckCheckin.Date.AddMonths(6);
        }

        // Lógica da Agenda 14 (Botão Avançar)
        private async void btnAvancar_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (pckQuarto.SelectedItem == null)
                {
                    await DisplayAlert("Atenção", "Por favor, selecione uma suíte.", "OK");
                    return;
                }
                
                Quarto quartoSelecionado = (Quarto)pckQuarto.SelectedItem;
                int qtdeAdultos = (int)stpAdultos.Value;
                int qtdeCriancas = (int)stpCriancas.Value;
                DateTime dataCheckin = dtpckCheckin.Date;
                DateTime dataCheckout = dtpckCheckout.Date;

                // Enviar os dados para a página "Sobre"
                await Navigation.PushAsync(new Sobre(
                    quartoSelecionado,
                    qtdeAdultos,
                    qtdeCriancas,
                    dataCheckin,
                    dataCheckout
                ));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", "Ocorreu um erro: " + ex.Message, "OK");
            }
        }
    }
}


