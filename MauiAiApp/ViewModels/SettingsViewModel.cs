using System.Windows.Input;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    private readonly IApiKeyService apiKeyService;

    public SettingsViewModel(IApiKeyService apiKeyService)
    {
        this.apiKeyService = apiKeyService;
        SaveCommand = new Command(async () => await SaveAsync(), CanSave);
        ClearCommand = new Command(async () => await ClearKeyAsync(), () => !IsLoading);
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

    public ICommand SaveCommand { get; }
    public ICommand ClearCommand { get; }

    private bool CanSave() => !IsLoading && !string.IsNullOrWhiteSpace(ApiKeyInput);

    protected override void OnIsLoadingChanged()
    {
        ((Command)SaveCommand).ChangeCanExecute();
        ((Command)ClearCommand).ChangeCanExecute();
    }

    public async Task LoadAsync()
    {
        bool hasKey = await apiKeyService.HasKeyAsync();
        StatusMessage = hasKey ? "קיים מפתח API שמור במכשיר ✔" : "עדיין לא נשמר מפתח API.";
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
            StatusMessage = "מפתח ה-API נשמר בצורה מוצפנת ✔";
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    public async Task ClearKeyAsync()
    {
        await apiKeyService.ClearKeyAsync();
        ApiKeyInput = string.Empty;
        ErrorMessage = string.Empty;
        StatusMessage = "מפתח ה-API נמחק מהמכשיר.";
    }
}
