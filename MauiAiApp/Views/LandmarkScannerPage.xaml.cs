using MauiAiApp.ViewModels;

namespace MauiAiApp.Views;

public partial class LandmarkScannerPage : ContentPage
{
    public LandmarkScannerPage(LandmarkScannerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
