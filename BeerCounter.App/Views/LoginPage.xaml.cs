using BeerCounter.App.Controls;
using BeerCounter.App.ViewModels;

namespace BeerCounter.App.Views;

public partial class LoginPage : BaseRefreshPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
