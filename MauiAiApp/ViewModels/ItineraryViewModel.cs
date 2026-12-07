using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

public class ItineraryViewModel : BaseViewModel
{
    private readonly IAiJsonService jsonService;

    public ItineraryViewModel(IAiJsonService jsonService)
    {
        this.jsonService = jsonService;
        GenerateCommand = new Command(async () => await GenerateAsync(), CanGenerate);
    }

    public ObservableCollection<ItineraryActivity> Activities { get; } = new();

    private string destination = string.Empty;
    public string Destination
    {
        get => destination;
        set
        {
            if (destination == value)
                return;
            destination = value;
            OnPropertyChanged();
            ((Command)GenerateCommand).ChangeCanExecute();
        }
    }

    private string itineraryTitle = string.Empty;
    public string ItineraryTitle
    {
        get => itineraryTitle;
        set
        {
            if (itineraryTitle == value)
                return;
            itineraryTitle = value;
            OnPropertyChanged();
        }
    }

    public ICommand GenerateCommand { get; }

    private bool CanGenerate() => !IsLoading && !string.IsNullOrWhiteSpace(Destination);

    protected override void OnIsLoadingChanged()
    {
        ((Command)GenerateCommand).ChangeCanExecute();
    }

    public async Task GenerateAsync()
    {
        if (!CanGenerate())
            return;

        IsLoading = true;
        ErrorMessage = string.Empty;
        Activities.Clear();
        ItineraryTitle = string.Empty;

        try
        {
            var schema = ItinerarySchema.Create(activityCount: 4);
            string prompt = $"צור מסלול יומי של 4 פעילויות בעברית ליעד: {Destination.Trim()}.";
            string rawJson = await jsonService.GetJsonAsync(prompt, schema, "trip_itinerary");

            TripItinerary parsed = ItineraryParser.Parse(rawJson);
            ItineraryTitle = $"מסלול יומי: {parsed.Destination}";
            foreach (var activity in parsed.Activities)
                Activities.Add(activity);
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
