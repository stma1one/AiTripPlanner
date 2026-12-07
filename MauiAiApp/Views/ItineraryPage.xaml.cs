using MauiAiApp.ViewModels;

namespace MauiAiApp.Views;

public partial class ItineraryPage : ContentPage
{
    public ItineraryPage(ItineraryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
