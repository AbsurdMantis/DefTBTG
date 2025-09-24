using DefTBTG.ViewModels;
using DefTBTG.Views;

namespace DefTBTG
{
    public partial class MainPage : ContentPage
    {
        private MainViewModel viewModel { get; }

        public MainPage(MainViewModel ViewModel)
        {

            InitializeComponent();
            viewModel = ViewModel;
            BindingContext = ViewModel;
            listaCliente.ItemsSource = ViewModel.Clientes;
        }

        private async void AddButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ClienteAdd(viewModel));

        }
    }
}
