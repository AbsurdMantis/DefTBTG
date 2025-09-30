using CommunityToolkit.Mvvm.ComponentModel;
using DefTBTG.DTO;
using DefTBTG.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace DefTBTG.ViewModels
{
    [ObservableObject]
    public partial class MainViewModel
    {
        [ObservableProperty]
        private Cliente _clienteForm;

        private ObservableCollection<Cliente> _clientes;
        public ObservableCollection<Cliente> Clientes
        {
            get => _clientes;
            set
            {
                _clientes = value;
                OnPropertyChanged(nameof(Clientes));
            }
        }

        private Cliente _selectedCliente;
        public Cliente SelectedCliente
        {
            get
            {
                return _selectedCliente;
            }
            set
            {
                _selectedCliente = value;
                OnPropertyChanged(nameof(SelectedCliente));
            }
        }

        private ClienteDTO _clienteEmEdicao;
        public ClienteDTO ClienteEmEdicao
        {
            get => _clienteEmEdicao;
            set
            {
                _clienteEmEdicao = value;
                OnPropertyChanged(nameof(ClienteEmEdicao));
            }
        }

        public ICommand SaveClienteCommand { get; }

        async Task SaveClienteAsync()
        {
            if (!ClienteForm.Validate())
            {
                await App.Current.MainPage.DisplayAlert("Atenção", "Corrija os erros.", "OK");
                return;
            }

            ClienteDTO clienteToSave = ClienteForm.toDTO();


            if (clienteToSave.Id == 0)
            {
                await App.DB.Create(clienteToSave);
            }
            else
            {
                await App.DB.Update(clienteToSave);
            }

            await GetClientes();
            await Shell.Current.GoToAsync("..");
        }

        public async Task GetClientes()
        {
            var clientDtoList = await App.DB.GetAll();
            var clientViewModelList = clientDtoList.Select(dto => new Cliente(dto));
            Clientes = new ObservableCollection<Cliente>(clientViewModelList);
        }

        public MainViewModel()
        {
            Clientes = new ObservableCollection<Cliente>();
            SaveClienteCommand = new Command(async () => await SaveClienteAsync());
        }
    }
}
