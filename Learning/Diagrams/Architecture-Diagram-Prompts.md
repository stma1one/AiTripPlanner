# תרשימי ארכיטקטורה ופרומפטים לתיק הפרויקט (883589)

קובץ זה נוצר אוטומטית מתוך קוד הפרויקט על ידי `Generate-Architecture-Diagrams.py`.
הוא מכיל את **תרשים זרימת המסכים (Screen Flow Diagram)** ואת **תרשים המחלקות (UML Class Diagram)** — כולל **תמונות PNG ויזואליות מוכנות** (`Learning/Images/Screen-Flow.png` ו-`Learning/Images/Architecture-UML.png`) — לשילוב בפרק **"מבנה / ארכיטקטורה של הפרויקט"** בתיק הפרויקט ובספר הלמידה (`MAUI-Learning-Book.pdf`).

---

## 1. תרשים זרימת מסכים (Screen Flow Diagram)

![תרשים זרימת מסכים (Screen Flow)](../Images/Screen-Flow.png)

```mermaid
flowchart TD
  AppShell(["AppShell (נקודת פתיחה וניווט)"])
  AppShell -->|"Shell Tab / Flyout"| MainPage
  AppShell -->|"Shell Tab / Flyout"| AskTripPage
  AppShell -->|"Shell Tab / Flyout"| TripChatPage
  AppShell -->|"Shell Tab / Flyout"| ItineraryPage
  AppShell -->|"Shell Tab / Flyout"| LandmarkScannerPage
  AppShell -->|"Shell Tab / Flyout"| SettingsPage
```

### פרומפט שמור ליצירת תרשים זרימת המסכים בעיצוב גרפי:
> צור תרשים זרימת מסכים (Screen Flow Diagram) נקי וברור עבור אפליקציית .NET MAUI. מסך הפתיחה וההיררכיה הראשיים מנוהלים ב-`AppShell`, והמסכים בפרויקט הם: `AskTripPage, ItineraryPage, LandmarkScannerPage, MainPage, SettingsPage, TripChatPage`. הצג חיצים ברורים למעברי הניווט (`Shell.Current.GoToAsync`) בין המסכים לפי מבנה ה-Mermaid שלעיל.

---

## 2. תרשים מחלקות (UML Class Diagram)

![תרשים מחלקות (UML Class Diagram)](../Images/Architecture-UML.png)

```mermaid
classDiagram
  direction TB
  class AppShell {
  }
  class AiServiceCollectionExtensions {
    +AddAiServices() IServiceCollection
  }
  class AiSettings {
    +AiProvider Provider
    +string Model
    +double Temperature
    +int MaxOutputTokens
    +string SystemInstruction
    +int MaxHistoryMessages
    +Validate() string?
  }
  class ChatOptionsFactory {
    +Create() ChatOptions
  }
  class AiErrors {
    +ToFriendlyMessage() string
  }
  class ChatClientMessageMapper {
    +ToChatMessages() List~AiChatMessage~
  }
  class ItineraryParser {
    +Parse() TripItinerary
  }
  class ItinerarySchema {
    +Create() JsonElement
  }
  class MissingApiKeyException {
  }
  class MainPage {
  }
  class ChatMessage {
    +MessageRole Role
    +DateTime Timestamp
  }
  class ItineraryActivity {
    +string Time
    +string Place
    +string Description
    +double EstimatedCostUsd
  }
  class MediaAttachment {
    +string FileName
    +string MimeType
    +byte[] Bytes
  }
  class TripItinerary {
    +string Destination
    +List~ItineraryActivity~ Activities
  }
  class ApiKeyService {
    +GetAsync() Task~string?~
    +SaveAsync() Task
    +Clear() void
    +HasKeyAsync() Task~bool~
  }
  class ChatClientChatService {
    +SendAsync() Task~string~
  }
  class ChatClientJsonService {
    +GetJsonAsync() Task~string~
  }
  class ChatClientMediaService {
    +AnalyzeMediaAsync() Task~string~
  }
  class ChatClientTextService {
    +AskAsync() Task~string~
    +StreamAsync() IAsyncEnumerable~string~
  }
  class GeminiChatClientFactory {
    +GetChatClientAsync() Task~IChatClient~
  }
  class IAiChatService {
    <<interface>>
  }
  class IAiJsonService {
    <<interface>>
  }
  class IAiMediaService {
    <<interface>>
  }
  class IAiTextService {
    <<interface>>
  }
  class IApiKeyService {
    <<interface>>
  }
  class IChatClientFactory {
    <<interface>>
  }
  class IMediaPickerService {
    <<interface>>
  }
  class MauiMediaPickerService {
    +PickPhotoAsync() Task~MediaAttachment?~
    +PickAudioOrVideoAsync() Task~MediaAttachment?~
    +GuessMimeType() string
  }
  class TravelTools {
    +ConvertToShekels() string
    +CalculateTripBudget() double
    +GetCurrentLocalTime() string
  }
  class AskTripViewModel {
    +ICommand AskCommand
    +ICommand StreamCommand
    +ICommand StopCommand
    +AskAsync() Task
    +StreamAsync() Task
    +Stop() void
  }
  class BaseViewModel {
  }
  class ItineraryViewModel {
    +ObservableCollection~ItineraryActivity~ Activities
    +ICommand GenerateCommand
    +GenerateAsync() Task
  }
  class LandmarkScannerViewModel {
    +ICommand PickPhotoCommand
    +ICommand PickAudioVideoCommand
    +ICommand AnalyzeCommand
    +PickPhotoAsync() Task
    +PickAudioOrVideoAsync() Task
    +AnalyzeAsync() Task
  }
  class SettingsViewModel {
    +ICommand SaveCommand
    +ICommand ClearCommand
    +LoadAsync() Task
    +SaveAsync() Task
    +ClearKey() void
  }
  class TripChatViewModel {
    +ObservableCollection~ChatMessage~ Messages
    +ICommand SendCommand
    +ICommand ClearCommand
    +SendAsync() Task
    +Clear() void
  }
  class AskTripPage {
  }
  class ItineraryPage {
  }
  class LandmarkScannerPage {
  }
  class SettingsPage {
  }
  class TripChatPage {
  }
  class FakeAiChatService {
    +string NextReply
    +List~IReadOnlyList~ChatMessage~~ SentHistories
    +SendAsync() Task~string~
  }
  class FakeAiJsonService {
    +string NextJson
    +GetJsonAsync() Task~string~
  }
  class FakeAiMediaService {
    +string NextAnalysis
    +MediaAttachment? LastMedia
    +AnalyzeMediaAsync() Task~string~
  }
  class FakeAiTextService {
    +string NextResponse
    +List~string~ StreamChunks
    +Exception? ExceptionToThrow
    +AskAsync() Task~string~
    +StreamAsync() IAsyncEnumerable~string~
  }
  class FakeApiKeyService {
    +string? Key
    +GetAsync() Task~string?~
    +SaveAsync() Task
    +Clear() void
    +HasKeyAsync() Task~bool~
  }
  class FakeMediaPickerService {
    +MediaAttachment? PhotoToReturn
    +MediaAttachment? AudioVideoToReturn
    +PickPhotoAsync() Task~MediaAttachment?~
    +PickAudioOrVideoAsync() Task~MediaAttachment?~
  }
  class InMemorySecureStorage {
    +GetAsync() Task~string?~
    +SetAsync() Task
    +Remove() bool
    +RemoveAll() void
  }
  class SmokeTests {
    +App_assembly_can_be_loaded_by_the_test_project() void
  }
  class ConfigurationTests {
    +DefaultSettings_WhenCreated_AreValid() void
    +Validate_WhenTemperatureOutOfRange_ReturnsError() void
    +ChatOptionsFactory_CopiesSettingsIntoChatOptions() void
    +ChatOptionsFactory_WhenOverrideProvided_OverridesSystemInstruction() void
    +AddAiServices_RegistersSettingsAsSingleton() void
    +AddAiServices_WhenSettingsInvalid_ThrowsInvalidOperationException() void
  }
  class ApiKeyTests {
    +SaveAndGetAsync_TrimsAndReturnsStoredKey() Task
    +GetAsync_WhenStorageEmpty_FallsBackToEnvironmentVariable() Task
    +SaveAsync_WhenKeyEmpty_ThrowsArgumentException() Task
    +SettingsViewModel_WhenInputEmpty_CannotExecuteSave() void
    +SettingsViewModel_SaveAsync_SavesKeyAndClearsInput() Task
  }
  class AskTripTests {
    +GeminiChatClientFactory_WhenNoApiKey_ThrowsMissingApiKeyException() Task
    +AskTripViewModel_WhenPromptEmpty_CannotSubmit() void
    +AskAsync_WhenServiceSucceeds_SetsAnswerAndClearsLoading() Task
    +StreamAsync_JoinsChunksAndCountsThem() Task
    +AskAsync_WhenMissingKeyThrown_ShowsFriendlyHebrewError() Task
  }
  class TripChatAndToolsTests {
    +ChatClientMessageMapper_MapsRolesAndRespectsMaxMessages() void
    +TravelTools_ConvertToShekels_CalculatesExpectedIls() void
    +TravelTools_CalculateTripBudget_ComputesTotal() void
    +TripChatViewModel_SendAsync_AddsUserAndModelMessages() Task
    +TripChatViewModel_Clear_EmptiesMessages() void
  }
  class ItineraryTests {
    +ItineraryParser_WithValidJson_ReturnsStructuredActivities() void
    +ItineraryParser_WithInvalidJson_ThrowsFormatException() void
    +ItineraryViewModel_GenerateAsync_PopulatesActivities() Task
    +ItineraryViewModel_WhenJsonBroken_ShowsFriendlyError() Task
  }
  class MediaAnalyzerTests {
    +GuessMimeType_MapsCommonExtensionsCorrectly() void
    +LandmarkScannerViewModel_WithoutMedia_CannotAnalyze() void
    +LandmarkScannerViewModel_PickAndAnalyze_ReturnsAnalysisResult() Task
  }
  class ProviderSwitchingTests {
    +GetChatClientAsync() Task~IChatClient~
    +AiSettings_DefaultProvider_IsGemini() void
    +DI_AllowsSwappingChatClientFactory_WithoutChangingServices() void
  }
  ContentPage <|-- MainPage
  INotifyPropertyChanged <|-- ChatMessage
  IApiKeyService <|-- ApiKeyService
  IAiChatService <|-- ChatClientChatService
  ChatClientChatService ..> IChatClientFactory : DI
  ChatClientChatService ..> AiSettings : DI
  IAiJsonService <|-- ChatClientJsonService
  ChatClientJsonService ..> IChatClientFactory : DI
  ChatClientJsonService ..> AiSettings : DI
  IAiMediaService <|-- ChatClientMediaService
  ChatClientMediaService ..> IChatClientFactory : DI
  ChatClientMediaService ..> AiSettings : DI
  IAiTextService <|-- ChatClientTextService
  ChatClientTextService ..> IChatClientFactory : DI
  ChatClientTextService ..> AiSettings : DI
  IChatClientFactory <|-- GeminiChatClientFactory
  GeminiChatClientFactory ..> IApiKeyService : DI
  GeminiChatClientFactory ..> AiSettings : DI
  IMediaPickerService <|-- MauiMediaPickerService
  BaseViewModel <|-- AskTripViewModel
  AskTripViewModel ..> IAiTextService : DI
  INotifyPropertyChanged <|-- BaseViewModel
  BaseViewModel <|-- ItineraryViewModel
  ItineraryViewModel ..> IAiJsonService : DI
  BaseViewModel <|-- LandmarkScannerViewModel
  LandmarkScannerViewModel ..> IAiMediaService : DI
  LandmarkScannerViewModel ..> IMediaPickerService : DI
  BaseViewModel <|-- SettingsViewModel
  SettingsViewModel ..> IApiKeyService : DI
  BaseViewModel <|-- TripChatViewModel
  TripChatViewModel ..> IAiChatService : DI
  ContentPage <|-- AskTripPage
  AskTripPage ..> AskTripViewModel : DI
  ContentPage <|-- ItineraryPage
  ItineraryPage ..> ItineraryViewModel : DI
  ContentPage <|-- LandmarkScannerPage
  LandmarkScannerPage ..> LandmarkScannerViewModel : DI
  ContentPage <|-- SettingsPage
  SettingsPage ..> SettingsViewModel : DI
  ContentPage <|-- TripChatPage
  TripChatPage ..> TripChatViewModel : DI
  IAiChatService <|-- FakeAiChatService
  IAiJsonService <|-- FakeAiJsonService
  IAiMediaService <|-- FakeAiMediaService
  IAiTextService <|-- FakeAiTextService
  IApiKeyService <|-- FakeApiKeyService
  IMediaPickerService <|-- FakeMediaPickerService
```

### פרומפט שמור ליצירת תרשים ה-UML בעיצוב גרפי:
> צור תרשים מחלקות UML תקני (UML Class Diagram) המחולק לשכבות MVVM (`Models`, `Services`, `ViewModels`, `Views`) עבור פרויקט ה-.NET MAUI, כולל קשרי ירושה (`<|--`), הכלה, והזרקת תלויות בבנאי (`..> DI`), בהתבסס על הגדרת ה-Mermaid שלעיל.
