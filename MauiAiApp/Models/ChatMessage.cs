using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiAiApp.Models;

public class ChatMessage : INotifyPropertyChanged
{
    public ChatMessage(MessageRole role, string text)
    {
        Role = role;
        this.text = text;
        Timestamp = DateTime.Now;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public MessageRole Role { get; }
    public DateTime Timestamp { get; }
    public bool IsUser => Role == MessageRole.User;
    public string SenderLabel => IsUser ? "אני" : "TripPlanner AI";

    private string text;
    public string Text
    {
        get => text;
        set
        {
            if (text == value)
                return;
            text = value;
            OnPropertyChanged();
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
