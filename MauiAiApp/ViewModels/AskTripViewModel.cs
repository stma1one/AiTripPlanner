using System.Windows.Input;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

public class AskTripViewModel : BaseViewModel
{
    private readonly IAiTextService aiTextService;
    private CancellationTokenSource? cancellation;

    public AskTripViewModel(IAiTextService aiTextService)
    {
        this.aiTextService = aiTextService;
        AskCommand = new Command(async () => await AskAsync(), CanSubmit);
        StreamCommand = new Command(async () => await StreamAsync(), CanSubmit);
        StopCommand = new Command(Stop, () => IsLoading);
    }

    private string prompt = string.Empty;
    public string Prompt
    {
        get => prompt;
        set
        {
            if (prompt == value)
                return;
            prompt = value;
            OnPropertyChanged();
            ((Command)AskCommand).ChangeCanExecute();
            ((Command)StreamCommand).ChangeCanExecute();
        }
    }

    private string answer = string.Empty;
    public string Answer
    {
        get => answer;
        set
        {
            if (answer == value)
                return;
            answer = value;
            OnPropertyChanged();
        }
    }

    private int chunkCount;
    public int ChunkCount
    {
        get => chunkCount;
        set
        {
            if (chunkCount == value)
                return;
            chunkCount = value;
            OnPropertyChanged();
        }
    }

    public ICommand AskCommand { get; }
    public ICommand StreamCommand { get; }
    public ICommand StopCommand { get; }

    private bool CanSubmit() => !IsLoading && !string.IsNullOrWhiteSpace(Prompt);

    protected override void OnIsLoadingChanged()
    {
        ((Command)AskCommand).ChangeCanExecute();
        ((Command)StreamCommand).ChangeCanExecute();
        ((Command)StopCommand).ChangeCanExecute();
    }

    public async Task AskAsync()
    {
        if (!CanSubmit())
            return;

        IsLoading = true;
        ErrorMessage = string.Empty;
        Answer = string.Empty;
        ChunkCount = 0;

        try
        {
            Answer = await aiTextService.AskAsync(Prompt);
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

    public async Task StreamAsync()
    {
        if (!CanSubmit())
            return;

        cancellation = new CancellationTokenSource();
        IsLoading = true;
        ErrorMessage = string.Empty;
        Answer = string.Empty;
        ChunkCount = 0;

        try
        {
            await foreach (string chunk in aiTextService.StreamAsync(Prompt, cancellation.Token))
            {
                Answer += chunk;
                ChunkCount++;
            }
        }
        catch (OperationCanceledException)
        {
            // המשתמש לחץ עצור — משאירים את הטקסט שכבר התקבל
        }
        catch (Exception ex)
        {
            ErrorMessage = AiErrors.ToFriendlyMessage(ex);
        }
        finally
        {
            cancellation.Dispose();
            cancellation = null;
            IsLoading = false;
        }
    }

    public void Stop()
    {
        cancellation?.Cancel();
    }
}
