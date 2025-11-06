// Nome do Ficheiro: App.xaml.cs
// (Esta é a versão correta para o seu projeto, que não usa AppShell)

using AppHotel.Models;

namespace AppHotel
{
    public partial class App : Application
    {
        // A sua ListaQuartos (da Agenda 13)
        // A PALAVRA "STATIC" FOI ADICIONADA AQUI.
        // Isto permite que a MainPage aceda a ela diretamente (App.ListaQuartos)
        // e corrige o "crash" (erro fatal) da tela roxa.
        public static List<Quarto> ListaQuartos = new List<Quarto>
        {
            new Quarto()
            {
                Descricao = "Suíte Super Luxo",
                ValorDiariaAdulto = 110.0,
                ValorDiariaCrianca = 55.0
            },
            new Quarto()
            {
                Descricao = "Suíte Luxo",
                ValorDiariaAdulto = 100.0,
                ValorDiariaCrianca = 50.0
            },
            new Quarto()
            {
                Descricao = "Suíte Single",
                ValorDiariaAdulto = 50.0,
                ValorDiariaCrianca = 0.0
            },
            new Quarto()
            {
                Descricao = "Suíte da Crise",
                ValorDiariaAdulto = 25.0,
                ValorDiariaCrianca = 12.5
            }
        };


        public App()
        {
            InitializeComponent();

            // ESTA É A LINHA CORRETA
            // (Voltámos a usar a NavigationPage, como na videoaula da Agenda 13)
            MainPage = new NavigationPage(new MainPage());
        }
    }
}

