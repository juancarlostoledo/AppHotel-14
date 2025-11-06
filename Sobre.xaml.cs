// Nome do Ficheiro: Sobre.xaml.cs
// (Substitua o seu ficheiro por este)

using AppHotel.Models; // Necessário para encontrar a classe Quarto
using System.Globalization; // Necessário para formatar a moeda (R$)

namespace AppHotel
{
    public partial class Sobre : ContentPage
    {
        // Construtor modificado para RECEBER os dados da MainPage
        public Sobre(Quarto quarto, int qtdeAdultos, int qtdeCriancas, DateTime dataCheckin, DateTime dataCheckout)
        {
            InitializeComponent();

            // --- Etapa de Cálculo (Lógica da Agenda 14) ---

            int diasEstadia = (dataCheckout - dataCheckin).Days;
            decimal valorDiariaAdultos = (decimal)qtdeAdultos * (decimal)quarto.ValorDiariaAdulto;
            decimal valorDiariaCriancas = (decimal)qtdeCriancas * (decimal)quarto.ValorDiariaCrianca;
            decimal valorTotalEstadia = (valorDiariaAdultos + valorDiariaCriancas) * diasEstadia;

            // --- Etapa de Exibição (Preenchendo os Labels do Sobre.xaml) ---
            
            // (Estes 'x:Name' precisam de existir no seu ficheiro Sobre.xaml)
            lblNomeSuite.Text = quarto.Descricao;
            lblAdultos.Text = qtdeAdultos.ToString();
            lblCriancas.Text = qtdeCriancas.ToString();
            
            lblCheckin.Text = dataCheckin.ToString("dd/MM/yyyy");
            lblCheckout.Text = dataCheckout.ToString("dd/MM/yyyy");
            lblEstadia.Text = diasEstadia.ToString() + " dias";

            lblValorTotal.Text = valorTotalEstadia.ToString("C", new CultureInfo("pt-BR"));
        }

        // Botão Voltar (Agenda 13)
        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }
        }
    }
}