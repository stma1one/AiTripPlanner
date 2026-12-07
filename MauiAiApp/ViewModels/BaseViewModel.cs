using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace MauiAiApp.ViewModels
{
	public abstract partial class BaseViewModel : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler? PropertyChanged;
		protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}
		private bool isLoading;
		public bool IsLoading
		{
			get => isLoading;
			set
			{
				if (isLoading == value)
					return;
				isLoading = value;
				OnPropertyChanged();
				OnIsLoadingChanged();
			}
		}
		private string errorMessage = string.Empty;
		public string ErrorMessage
		{
			get => errorMessage;
			set
			{
				if (errorMessage == value)
					return;
				errorMessage = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(HasError));
			}
		}
		public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
		protected virtual void OnIsLoadingChanged()
		{
		}
	}
}
