using DefTBTG.ViewModels;

namespace DefTBTG
{
    public partial class MainPage : ContentPage
    {

        public MainPage(MainViewModel ViewModel)
        {

            InitializeComponent();
            BindingContext = ViewModel;
            listaCliente.ItemsSource = ViewModel.GetClientes();
        }
    }
}
