using BeerCounter.App.Controls;
using BeerCounter.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace BeerCounter.App.Views;

public partial class ProfilePage : BaseRefreshPage
{
    public ProfilePage()
        : this(App.Services.GetRequiredService<ProfileViewModel>())
    {
    }

    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
