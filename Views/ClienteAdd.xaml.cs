using DefTBTG.ViewModels;

namespace DefTBTG.Views;

public partial class ClienteAdd : ContentPage
{
    //O correto aqui seria ou fazer um mediator pra adicionar esse novo cliente, ou criar o banco de dados, ou uma vm separada que
    //administrasse a lógica a depender do tempo voltamos e refatoramos isso mas por enquanto joga toda a regra de negócio na main
    private MainViewModel viewModel { get; }
    public ClienteAdd(MainViewModel ViewModel)
    {
        InitializeComponent();
        viewModel = ViewModel;
        BindingContext = viewModel;
    }

    private async void CancelCliente_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage(viewModel));
    }
}