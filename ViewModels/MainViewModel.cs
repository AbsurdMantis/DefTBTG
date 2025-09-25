using DefTBTG.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace DefTBTG.ViewModels
{
    public class MainViewModel : BaseViewModel
    {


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
            // Inicializa o command no construtor
            SaveClienteCommand = new Command(async () => await SaveClienteAsync());
        }

        // Método que será chamado pelo Command
        async Task SaveClienteAsync()
        {
            // Verifica se é um novo cliente (sem Id) ou um existente
            if (ClienteEmEdicao.Id == 0)
            {
                // Lógica de Adicionar
                await App.DB.Create(ClienteEmEdicao);
            }
            else
            {
                // Lógica de Editar
                await App.DB.Update(ClienteEmEdicao);
            }

            // Limpa o objeto de edição e recarrega a lista principal
            ClienteEmEdicao = null;
            await GetClientes();

            // Volta para a página anterior
            await Shell.Current.GoToAsync("..");
        }

        public async Task GetClientes()
        {
            var clientList = await App.DB.GetAll();
            Clientes = new ObservableCollection<Cliente>(clientList);
        }
    }
}
