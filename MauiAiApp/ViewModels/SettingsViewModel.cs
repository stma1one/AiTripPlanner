using MauiAiApp.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MauiAiApp.ViewModels
{
	public partial class SettingsViewModel : BaseViewModel
	{
		private readonly IApiKeyService apiKeyService;
		public SettingsViewModel(IApiKeyService apiKeyService)
		{
			this.apiKeyService = apiKeyService;
			SaveCommand = new Command(async () => await SaveAsync(), CanSave);
		}
		private string apiKeyInput = string.Empty;
		public string ApiKeyInput
		{
			get => apiKeyInput;
			set
			{
				if (apiKeyInput == value)
					return;
				apiKeyInput = value;
				OnPropertyChanged();
				((Command)SaveCommand).ChangeCanExecute();
			}
		}
		private string statusMessage = string.Empty;
		public string StatusMessage
		{
			get => statusMessage;
			set
			{
				if (statusMessage == value)
					return;
				statusMessage = value;
				OnPropertyChanged();
			}
		}
		public ICommand SaveCommand
		{
			get;
		}
		private bool CanSave()
		{
			return !IsLoading && !string.IsNullOrWhiteSpace(ApiKeyInput);
		}
		protected override void OnIsLoadingChanged()
		{
			((Command)SaveCommand).ChangeCanExecute();
		}
		public async Task LoadAsync()
		{
			bool hasKey = await apiKeyService.HasKeyAsync();
			StatusMessage = hasKey ? ".קיים מפתח שמור ✔" : "עדיין לא נשמר מפתח";
		}
		public async Task SaveAsync()
		{
			if (!CanSave())
				return;
			IsLoading = true;
			ErrorMessage = string.Empty;
			try
			{
				await apiKeyService.SaveKeyAsync(ApiKeyInput);
				ApiKeyInput = string.Empty;
			     StatusMessage = "✔ המפתח נשמר בהצלחה";
			} 
			catch(Exception ex)
			{
				ErrorMessage = $":שמירת המפתח נכשלה{ ex.Message}";
			}
			finally
{
				IsLoading = false;
			}
		}
	}
}
