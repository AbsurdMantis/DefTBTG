
using CommunityToolkit.Mvvm.ComponentModel;
using DefTBTG.DTO;
using System.ComponentModel.DataAnnotations;

namespace DefTBTG.Models
{
    public partial class Cliente : ObservableValidator
    {
        public int Id { get; }

        [ObservableProperty]
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MinLength(2, ErrorMessage = "O nome deve ter no mínimo 2 caracteres.")]
        private string _name;

        [ObservableProperty]
        [Required(ErrorMessage = "O sobrenome é obrigatório.")]
        private string _lastName;

        [ObservableProperty]
        [Range(1, 120, ErrorMessage = "A idade deve ser um número válido entre 1 e 120.")]
        private int _age;

        [ObservableProperty]
        [Required(ErrorMessage = "O endereço é obrigatório.")]
        private string _adress;

        public Cliente(ClienteDTO cliente)
        {
            Id = cliente.Id;
            _name = cliente.Name;
            _lastName = cliente.LastName;
            _age = cliente.Age;
            _adress = cliente.Adress;
        }

        public ClienteDTO toDTO()
        {
            return new ClienteDTO
            {
                Id = this.Id,
                Name = this.Name,
                LastName = this.LastName,
                Age = this.Age,
                Adress = this.Adress
            };
        }

        public bool Validate()
        {
            ClearErrors();

            ValidateAllProperties();

            return !HasErrors;
        }
    }
}
