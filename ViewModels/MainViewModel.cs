using DefTBTG.Models;
using System.Collections.ObjectModel;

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

        public MainViewModel()
        {
            Clientes = new ObservableCollection<Cliente>();
        }

        public async Task GetClientes()
        {
            var clientList = await App.DB.GetAll();
            Clientes = new ObservableCollection<Cliente>(clientList);
        }
    }
}
