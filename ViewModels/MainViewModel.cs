using DefTBTG.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace DefTBTG.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        //Aqui era suposto ter uma regra de negócio só pra tratação de input usando o
        //observable validator pra não permitir o input de caixa vazia muito menos o string nas
        //idades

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

        private Cliente _clienteEmEdicao;
        public Cliente ClienteEmEdicao
        {
            get => _clienteEmEdicao;
            set
            {
                _clienteEmEdicao = value;
                OnPropertyChanged(nameof(ClienteEmEdicao));
            }
        }

        public ICommand SaveClienteCommand { get; }

        public MainViewModel()
        {
            Clientes = new ObservableCollection<Cliente>();
            SaveClienteCommand = new Command(async () => await SaveClienteAsync());
        }

        async Task SaveClienteAsync()
        {
            if (ClienteEmEdicao.Id == 0)
            {
                await App.DB.Create(ClienteEmEdicao);
            }
            else
            {
                await App.DB.Update(ClienteEmEdicao);
            }

            ClienteEmEdicao = null;
            await GetClientes();

            await Shell.Current.GoToAsync("..");
        }

        public async Task GetClientes()
        {
            var clientList = await App.DB.GetAll();
            Clientes = new ObservableCollection<Cliente>(clientList);
        }
    }
}
