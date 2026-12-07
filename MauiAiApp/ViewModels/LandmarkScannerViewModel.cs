using System.Windows.Input;
using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

public class LandmarkScannerViewModel : BaseViewModel
{
    private readonly IAiMediaService mediaService;
    private readonly IMediaPickerService pickerService;

    public LandmarkScannerViewModel(IAiMediaService mediaService, IMediaPickerService pickerService)
    {
        this.mediaService = mediaService;
        this.pickerService = pickerService;
        PickPhotoCommand = new Command(async () => await PickPhotoAsync(), () => !IsLoading);
        PickAudioVideoCommand = new Command(async () => await PickAudioOrVideoAsync(), () => !IsLoading);
        AnalyzeCommand = new Command(async () => await AnalyzeAsync(), CanAnalyze);
    }

    private MediaAttachment? selectedMedia;
    public MediaAttachment? SelectedMedia
    {
        get => selectedMedia;
        set
        {
            if (selectedMedia == value)
                return;
            selectedMedia = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectedMediaLabel));
            ((Command)AnalyzeCommand).ChangeCanExecute();
        }
    }

    public string SelectedMediaLabel =>
        SelectedMedia is null
            ? "עדיין לא נבחר קובץ מדיה."
            : $"נבחר: {SelectedMedia.FileName} ({SelectedMedia.MimeType})";

    private string prompt = "זהה את המקום, השלט או התוכן שבקובץ ותן הסבר קצר ומעניין בעברית למטיילים.";
    public string Prompt
    {
        get => prompt;
        set
        {
            if (prompt == value)
                return;
            prompt = value;
            OnPropertyChanged();
            ((Command)AnalyzeCommand).ChangeCanExecute();
        }
    }

    private string analysisResult = string.Empty;
    public string AnalysisResult
    {
        get => analysisResult;
        set
        {
            if (analysisResult == value)
                return;
            analysisResult = value;
            OnPropertyChanged();
        }
    }

    public ICommand PickPhotoCommand { get; }
    public ICommand PickAudioVideoCommand { get; }
    public ICommand AnalyzeCommand { get; }

    private bool CanAnalyze() => !IsLoading && SelectedMedia is not null && !string.IsNullOrWhiteSpace(Prompt);

    protected override void OnIsLoadingChanged()
    {
        ((Command)PickPhotoCommand).ChangeCanExecute();
        ((Command)PickAudioVideoCommand).ChangeCanExecute();
        ((Command)AnalyzeCommand).ChangeCanExecute();
    }

    public async Task PickPhotoAsync()
    {
        ErrorMessage = string.Empty;
        try
        {
            var media = await pickerService.PickPhotoAsync();
            if (media is not null)
                SelectedMedia = media;
        }
        catch (Exception ex)
        {
            ErrorMessage = AiErrors.ToFriendlyMessage(ex);
        }
    }

    public async Task PickAudioOrVideoAsync()
    {
        ErrorMessage = string.Empty;
        try
        {
            var media = await pickerService.PickAudioOrVideoAsync();
            if (media is not null)
                SelectedMedia = media;
        }
        catch (Exception ex)
        {
            ErrorMessage = AiErrors.ToFriendlyMessage(ex);
        }
    }

    public async Task AnalyzeAsync()
    {
        if (!CanAnalyze() || SelectedMedia is null)
            return;

        IsLoading = true;
        ErrorMessage = string.Empty;
        AnalysisResult = string.Empty;

        try
        {
            AnalysisResult = await mediaService.AnalyzeMediaAsync(Prompt, SelectedMedia);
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
}
