using BeerCounter.App.Controls;
using BeerCounter.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace BeerCounter.App.Views;

public partial class DashboardPage : BaseRefreshPage
{
    public DashboardPage()
        : this(App.Services.GetRequiredService<DashboardViewModel>())
    {
    }

    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
