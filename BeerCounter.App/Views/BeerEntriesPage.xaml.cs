using BeerCounter.App.Controls;
using BeerCounter.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace BeerCounter.App.Views;

public partial class BeerEntriesPage : BaseRefreshPage
{
    public BeerEntriesPage()
        : this(App.Services.GetRequiredService<BeerEntriesViewModel>())
    {
    }

    public BeerEntriesPage(BeerEntriesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
