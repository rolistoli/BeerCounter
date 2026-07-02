using CommunityToolkit.Maui.Behaviors;
using Microsoft.Maui.Controls.Xaml;

namespace BeerCounter.App.Controls;

[ContentProperty(nameof(PageContent))]
public class BaseRefreshPage : ContentPage
{
    private readonly ActivityIndicator _activityIndicator;
    private readonly Grid _layout;
    private readonly RefreshView _refreshView;

    public static readonly BindableProperty PageContentProperty = BindableProperty.Create(
        nameof(PageContent),
        typeof(View),
        typeof(BaseRefreshPage),
        default(View),
        propertyChanged: OnPageContentChanged);

    public static readonly BindableProperty UseRefreshViewProperty = BindableProperty.Create(
        nameof(UseRefreshView),
        typeof(bool),
        typeof(BaseRefreshPage),
        true,
        propertyChanged: OnUseRefreshViewChanged);

    public BaseRefreshPage()
    {
        var appearingBehavior = new EventToCommandBehavior
        {
            EventName = nameof(Appearing)
        };
        appearingBehavior.SetBinding(
            EventToCommandBehavior.CommandProperty,
            new Binding($"{nameof(BindingContext)}.AppearingCommand", source: this));
        Behaviors.Add(appearingBehavior);

        _refreshView = new RefreshView();
        _refreshView.SetBinding(RefreshView.CommandProperty, "RefreshCommand");
        _refreshView.SetBinding(RefreshView.IsRefreshingProperty, new Binding("IsRefreshing", BindingMode.TwoWay));

        _activityIndicator = new ActivityIndicator
        {
            HorizontalOptions = LayoutOptions.Center,
            InputTransparent = true,
            IsVisible = false,
            VerticalOptions = LayoutOptions.Center,
            ZIndex = 1
        };
        _activityIndicator.SetBinding(ActivityIndicator.IsRunningProperty, "IsBusy");
        _activityIndicator.SetBinding(VisualElement.IsVisibleProperty, "IsBusy");

        _layout = new Grid();

        base.Content = _layout;
    }

    public View? PageContent
    {
        get => (View?)GetValue(PageContentProperty);
        set => SetValue(PageContentProperty, value);
    }

    public bool UseRefreshView
    {
        get => (bool)GetValue(UseRefreshViewProperty);
        set => SetValue(UseRefreshViewProperty, value);
    }

    private static void OnPageContentChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((BaseRefreshPage)bindable).ApplyPageContent();
    }

    private static void OnUseRefreshViewChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((BaseRefreshPage)bindable).ApplyPageContent();
    }

    private void ApplyPageContent()
    {
        _layout.Children.Clear();

        if (UseRefreshView)
        {
            _refreshView.Content = PageContent;
            _layout.Children.Add(_refreshView);
        }
        else
        {
            _refreshView.Content = null;

            if (PageContent is not null)
            {
                _layout.Children.Add(PageContent);
            }
        }

        _layout.Children.Add(_activityIndicator);
    }
}
