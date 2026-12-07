using MauiAiApp.ViewModels;

namespace MauiAiApp.Views;

public partial class SettingsPage : ContentPage
{
	SettingsViewModel ViewModel;
	public SettingsPage(SettingsViewModel vm)
	{
		InitializeComponent();
		ViewModel = vm;
		BindingContext = ViewModel;
	}
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await ViewModel.LoadAsync();
	}
}