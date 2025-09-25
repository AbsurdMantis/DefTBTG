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
        }

        protected async override void OnAppearing()
        {
            base.OnAppearing();
            await viewModel.GetClientes();

        }

        private async void AddButton_Clicked(object sender, EventArgs e)
        {
            viewModel.ClienteEmEdicao = new Cliente();
            await Navigation.PushAsync(new ClienteAdd(viewModel));

        }

        //aqui foi tudo quick and dirty, o mesmo vale pro resto da codebase mas o ideal não seria
        //colocar tantas responsabilidades nesse evento principalmente pq ele trigga em
        //situações além de um select(deselect, interação com troca de foco, etc)
        private async void listaCliente_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            viewModel.SelectedCliente = (Cliente)e.CurrentSelection.FirstOrDefault();

            if (viewModel.SelectedCliente == null)
            {
                return;
            }

            //Outra coisa, normalmente sempre pretira o uso de popups pra algo como um componente custom, ou uma
            //window, normalmente esses componentes não conseguem segurar nenhuma responsabilidade
            //adicional por isso que em outras frameworks usamos uma nova window com helper interop pra parecer um
            //popup. Creio que por isso que o Community toolkit fez o popup deles pra Maui
            string fullname = string.Concat(viewModel.SelectedCliente.Name, " ", viewModel.SelectedCliente.LastName);
            string action = await DisplayActionSheet($"Ações para Cliente: {fullname}", "Cancel", null, "Editar", "Apagar");

            if (action == "Editar")
            {
                viewModel.ClienteEmEdicao = new Cliente
                {
                    Id = viewModel.SelectedCliente.Id,
                    Name = viewModel.SelectedCliente.Name,
                    LastName = viewModel.SelectedCliente.LastName,
                    Age = viewModel.SelectedCliente.Age,
                    Adress = viewModel.SelectedCliente.Adress
                };

                await Navigation.PushAsync(new ClienteAdd(viewModel));
            }
            else if (action == "Apagar")
            {
                await App.DB.Delete(viewModel.SelectedCliente.Id);
                viewModel.Clientes.Remove(viewModel.SelectedCliente);
            }

        }
    }
}
