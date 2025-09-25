using DefTBTG.Models;
using DefTBTG.ViewModels;

namespace DefTBTG.Views;

public partial class ClienteEdit : ContentPage
{
    private MainViewModel viewModel { get; }
    public ClienteEdit(MainViewModel ViewModel)
    {
        InitializeComponent();
        viewModel = ViewModel;
        BindingContext = viewModel;

    }


    private void UpdateCliente_Clicked(object sender, EventArgs e)
    {
        Cliente updateCliente = new() { Id = viewModel.SelectedCliente.Id, Name = ent_name.Text, LastName = ent_lastName.Text, Age = ent_Age.Text, Adress = ent_address.Text };
        App.DB.Update(updateCliente);
    }

    private void CancelUpdate_Clicked(object sender, EventArgs e)
    {

    }

    private void DeleteCliente_Clicked(object sender, EventArgs e)
    {

    }
}