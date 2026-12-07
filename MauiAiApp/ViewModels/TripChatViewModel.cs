using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

public class TripChatViewModel : BaseViewModel
{
    private readonly IAiChatService chatService;

    public TripChatViewModel(IAiChatService chatService)
    {
        this.chatService = chatService;
        SendCommand = new Command(async () => await SendAsync(), CanSend);
        ClearCommand = new Command(Clear, () => !IsLoading);
    }

    public ObservableCollection<ChatMessage> Messages { get; } = new();

    private string draft = string.Empty;
    public string Draft
    {
        get => draft;
        set
        {
            if (draft == value)
                return;
            draft = value;
            OnPropertyChanged();
            ((Command)SendCommand).ChangeCanExecute();
        }
    }

    public ICommand SendCommand { get; }
    public ICommand ClearCommand { get; }

    private bool CanSend() => !IsLoading && !string.IsNullOrWhiteSpace(Draft);

    protected override void OnIsLoadingChanged()
    {
        ((Command)SendCommand).ChangeCanExecute();
        ((Command)ClearCommand).ChangeCanExecute();
    }

    public async Task SendAsync()
    {
        if (!CanSend())
            return;

        string userText = Draft.Trim();
        Draft = string.Empty;
        ErrorMessage = string.Empty;

        Messages.Add(new ChatMessage(MessageRole.User, userText));

        IsLoading = true;
        try
        {
            string reply = await chatService.SendAsync(Messages);
            Messages.Add(new ChatMessage(MessageRole.Model, reply));
        }
        catch (Exception ex)
        {
            ErrorMessage = AiErrors.ToFriendlyMessage(ex);
        }
        finally
        {
            IsLoading = false;
        }
    }

    public void Clear()
    {
        Messages.Clear();
        ErrorMessage = string.Empty;
    }
}
