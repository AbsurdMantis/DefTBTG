using DefTBTG.Models;
using System.Collections.ObjectModel;

namespace DefTBTG.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public ObservableCollection<Cliente> Clientes { get; set; }

        public MainViewModel()
        {
            Clientes = new ObservableCollection<Cliente>();
        }

        public ObservableCollection<Cliente> GetClientes()
        {
            return new ObservableCollection<Cliente>
            {
                new() { Name = "Roberto", LastName = "Carlos", Adress = "Av. D", Age = "21" },
                new() { Name = "Roberto", LastName = "Carlos", Adress = "Av. D", Age = "21" },
                new() { Name = "Roberto", LastName = "Carlos", Adress = "Av. D", Age = "21" }
            };
        }
    }
}
