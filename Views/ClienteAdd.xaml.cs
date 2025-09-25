using DefTBTG.ViewModels;

namespace DefTBTG.Views;

public partial class ClienteAdd : ContentPage
{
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