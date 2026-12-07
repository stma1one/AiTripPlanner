using MauiAiApp.ViewModels;

namespace MauiAiApp.Views;

public partial class TripChatPage : ContentPage
{
    public TripChatPage(TripChatViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
