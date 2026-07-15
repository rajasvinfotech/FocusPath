using Microsoft.AspNetCore.Components.WebView.Maui;

namespace FocusPath.App;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        AppBlazorWebView.RootComponents.Add(
            new RootComponent
            {
                Selector = "#app",
                ComponentType = typeof(Routes)
            });
    }
}