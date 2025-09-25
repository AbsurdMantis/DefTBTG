using DefTBTG.Models;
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
            BindingContext = ViewModel;
        }

        protected async override void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.GetClientes();

        }

        private async void AddButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ClienteAdd(viewModel));

        }

        private async void listaCliente_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            viewModel.SelectedCliente = (Cliente)e.CurrentSelection.FirstOrDefault();

            if (viewModel.SelectedCliente == null)
            {
                return;
            }

            string fullname = string.Concat(viewModel.SelectedCliente.Name, " ", viewModel.SelectedCliente.LastName);
            string action = await DisplayActionSheet($"Ações para Cliente: {fullname}", "Cancel", null, "Editar", "Apagar");

            if (action == "Editar")
            {
                await Navigation.PushAsync(new ClienteEdit(viewModel));
            }

            if (action == "Apagar")
            {
                await App.DB.Delete(viewModel.SelectedCliente.Id);
                viewModel.Clientes.Remove(viewModel.SelectedCliente);
            }


        }
    }
}
