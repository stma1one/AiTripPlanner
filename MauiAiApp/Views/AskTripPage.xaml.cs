using MauiAiApp.ViewModels;

namespace MauiAiApp.Views;

public partial class AskTripPage : ContentPage
{
    public AskTripPage(AskTripViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
