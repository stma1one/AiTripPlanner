# מדריך 2ב · מפתח API מחוץ לקוד: SecureStorage ומסך הגדרות

**Branch:** `step-02-api-key` · **ממשיך מ:** `step-01-configuration`
**קריאה מקדימה:** `Step-02a-Api-Key-Security-Guide` ("ניהול מפתח API: דרכים ואבטחה")

## המטרה והזרימה

**מה המשתמש מקבל בסוף השלב?**
מסך הגדרות (`SettingsPage`) שבו המשתמש מדביק את מפתח ה-API שלו (ל-Gemini, או לכל ספק אחר כמו OpenAI / Claude), שומר אותו בצורה מוצפנת במכשיר (`SecureStorage`), או מוחק אותו — בלי שהמפתח ייכנס אי-פעם לקוד או ל-git.

![צילום מסך חי של SettingsPage בסוף השלב](../Images/SettingsPage-live.png)

**איך הזרימה עובדת (צעד אחר צעד)?**
1. **שמירת המפתח:** המשתמש פותח את `SettingsPage`, מדביק את מפתח ה-API ולוחץ **"שמור"**.
2. `SettingsViewModel` מפעיל את `SaveCommand` וקורא ל-`IApiKeyService.SaveKeyAsync(apiKey)`.
3. `ApiKeyService` שומר את המפתח מוצפן במכשיר דרך `ISecureStorage` (Android Keystore / Keychain / DPAPI).
4. **קריאת המפתח (בשלבים הבאים):** כששירות AI צריך מפתח, הוא קורא ל-`ApiKeyService.GetKeyAsync()`. השירות מחזיר קודם כל את המפתח ששמור ב-`SecureStorage`, ורק אם לא נשמר שם כלום — בודק כגיבוי אופציונלי את משתנה הסביבה `GEMINI_API_KEY` (לנוחות פיתוח במחשב).

**מה בונים בפועל בשלב הזה?**
- שירות מפתח: `IApiKeyService` ו-`ApiKeyService` (מעל `ISecureStorage`).
- בסיס MVVM: `BaseViewModel` (עם `INotifyPropertyChanged` ו-`IsLoading`).
- מסך הגדרות מלא: `SettingsViewModel` + `SettingsPage.xaml` ורישום ב-`AppShell` וב-DI.

## 1. הממשק IApiKeyService

שאר האפליקציה לא צריכה לדעת **איפה** נמצא המפתח. היא רק מבקשת אותו:

```csharp
namespace MauiAiApp.Services;

/// <summary>
/// אחראי על מפתח ה-API: שמירה, קריאה ומחיקה.
/// שאר הקוד לא יודע (ולא צריך לדעת) איפה המפתח נשמר.
/// </summary>
public interface IApiKeyService
{
    Task<string?> GetKeyAsync();
    Task SaveKeyAsync(string apiKey);
    Task ClearKeyAsync();
    Task<bool> HasKeyAsync();
}
```

## 2. המימוש `ApiKeyService`

### לפני הקוד: מה חשוב להבין ב-`ApiKeyService`?
1. **למה מקבלים `ISecureStorage` בבנאי (ולא קוראים ישירות ל-`SecureStorage.Default`)?**
   כי `SecureStorage.Default` תלוי במערכת ההפעלה (Keystore באנדרואיד / DPAPI ב-Windows). כשמקבלים אותו דרך הממשק `ISecureStorage`, אפשר להחליף אותו בבדיקות יחידה ב-`InMemorySecureStorage` פשוט שרץ בזיכרון.
2. **סדר העדיפויות בקריאת המפתח (`GetKeyAsync`):**
   קודם בודקים אם המשתמש שמר מפתח ב-`SecureStorage`. **רק אם ריק**, בודקים כגיבוי את משתנה הסביבה `GEMINI_API_KEY`.
3. **למה יש `Func<string, string?> ReadEnvironmentVariable`?**
   זהו "תפר" (Seam) לבדיקות: ברירת המחדל שלו היא `Environment.GetEnvironmentVariable`, אבל בבדיקות יחידה אפשר להחליף אותו בפונקציית דמה כדי לא לקרוא משתני סביבה אמיתיים מהמחשב של התלמיד.
4. **למה `Sanitize(...)` (ולא רק `Trim()`)?**
   כשמדביקים מפתח מ-Google AI Studio או מפענחים אותו מ-`SecureStorage` באנדרואיד, לעיתים מצטרף רווח או תו בקרה נסתר (`'\0'` / `0x00`). `Trim()` לבדו אינו מסיר `'\0'`, ואז שליחת המפתח ב-HTTP Header נכשלת. `Sanitize` מסירה את כל תווי הבקרה (`!char.IsControl(c)`) וגם רווחים — גם בשמירה וגם בקריאה.

### הקוד: `Services/ApiKeyService.cs`

```csharp
namespace MauiAiApp.Services;

/// <summary>
/// שומר את המפתח ב-SecureStorage של המכשיר (Keychain / Keystore / DPAPI).
/// אם אין מפתח שמור - מנסה משתנה סביבה GEMINI_API_KEY (נוח לפיתוח במחשב).
/// המפתח אף פעם לא כתוב בקוד ולא נכנס ל-git.
/// </summary>
public class ApiKeyService : IApiKeyService
{
    public const string StorageKey = "gemini_api_key";
    public const string EnvironmentVariableName = "GEMINI_API_KEY";

    private readonly ISecureStorage secureStorage;

    public ApiKeyService(ISecureStorage secureStorage)
    {
        this.secureStorage = secureStorage;
    }

    /// <summary>מאפשר לבדיקות להחליף את קריאת משתני הסביבה.</summary>
    public Func<string, string?> ReadEnvironmentVariable { get; set; } = Environment.GetEnvironmentVariable;

    public async Task<string?> GetKeyAsync()
    {
        string? stored = await secureStorage.GetAsync(StorageKey);
        string? cleanedStored = Sanitize(stored);
        if (!string.IsNullOrEmpty(cleanedStored))
            return cleanedStored;

        string? fromEnvironment = ReadEnvironmentVariable(EnvironmentVariableName);
        string? cleanedEnv = Sanitize(fromEnvironment);
        return string.IsNullOrEmpty(cleanedEnv) ? null : cleanedEnv;
    }

    public async Task SaveKeyAsync(string apiKey)
    {
        string? cleaned = Sanitize(apiKey);
        if (string.IsNullOrEmpty(cleaned))
            throw new ArgumentException("המפתח ריק.", nameof(apiKey));

        await secureStorage.SetAsync(StorageKey, cleaned);
    }

    private static string? Sanitize(string? apiKey)
    {
        if (string.IsNullOrEmpty(apiKey))
            return string.Empty;
        return new string(apiKey.Where(c => !char.IsControl(c)).ToArray()).Trim();
    }

    public Task ClearKeyAsync()
    {
        secureStorage.Remove(StorageKey);
        return Task.CompletedTask;
    }

    public async Task<bool> HasKeyAsync()
    {
        return await GetKeyAsync() is not null;
    }
}
```

נקודות חשובות:
- מקבלים `ISecureStorage` בבנאי ולא משתמשים ישירות ב-`SecureStorage.Default`. כך בבדיקות מזריקים מימוש בזיכרון.
- סדר העדיפויות: SecureStorage ← משתנה סביבה. אם המשתמש שמר מפתח - הוא קובע.
- `Trim()` - רווח מיותר בהדבקה הוא תקלה נפוצה מאוד.
- `ReadEnvironmentVariable` הוא "תפר" (seam) לבדיקות: בבדיקה לא רוצים לקרוא את משתני הסביבה האמיתיים של המחשב.

## 3. `BaseViewModel` — הבסיס לכל המסכים

### לפני הקוד: 4 מושגים שכדאי להכיר כאן
כל ה-ViewModels בפרויקט יורשים מ-`BaseViewModel` כדי לא לשכפל קוד בסיסי של MVVM:
1. **`INotifyPropertyChanged` ו-`OnPropertyChanged`:** כך ה-ViewModel מודיע למסך ה-XAML *"הערך של תכונה X השתנה, תעדכן את התצוגה!"*.
2. **`[CallerMemberName]`:** תכונה (Attribute) של C# שממלאת אוטומטית את שם המאפיין שקרא ל-`OnPropertyChanged()`, כך שלא צריך לכתוב `"IsLoading"` כמחרוזת ידנית.
3. **`IsLoading` ו-`ErrorMessage` / `HasError`:** כל מסך שפונה ל-AI צריך להציג מצב טעינה (`ActivityIndicator`) והודעת שגיאה ידידותית (במקום `Page.IsBusy` המיושן).
4. **`protected virtual void OnIsLoadingChanged()`:** מתודה "ריקה" ש-ViewModels יורשים יכולים לדרוס (`override`) כדי לעדכן כפתורים (`ChangeCanExecute`) ברגע שטעינה מתחילה או נגמרת.

### הקוד: `ViewModels/BaseViewModel.cs`

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiAiApp.ViewModels;

/// <summary>
/// בסיס לכל ה-ViewModels: INotifyPropertyChanged + מצב טעינה + הודעת שגיאה.
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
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

    /// <summary>נקרא כש-IsLoading משתנה. שימושי לעדכון CanExecute של פקודות.</summary>
    protected virtual void OnIsLoadingChanged()
    {
    }
}
```

> עקרון כתיבה נקי: Setter מפורש (עם בדיקת שוויון ו-`OnPropertyChanged`) לפני קיצורים כמו `SetProperty`. ו-`IsLoading` ב-ViewModel עם `ActivityIndicator` - לא `Page.IsBusy`.

## 4. `SettingsViewModel` — לוגיקת מסך ההגדרות

### לפני הקוד: מה ה-ViewModel הזה עושה?
- מחזיק את הטקסט שהמשתמש מקליד (`ApiKeyInput`) ואת הודעת המצב (`StatusMessage`, למשל `"קיים מפתח שמור ✔"`).
- חושף פקודה (`SaveCommand`) עם תנאי הפעלה **`CanSave()`**: הכפתור "שמור" פעיל **רק** כשהשדה לא ריק ואין כרגע פעולת טעינה (`!IsLoading && !string.IsNullOrWhiteSpace(ApiKeyInput)`).
- בכל שינוי של `ApiKeyInput` או `IsLoading`, קוראים ל-`ChangeCanExecute()` כדי שהכפתור ב-XAML יידלק או ייכבה אוטומטית.
- המתודה `LoadAsync()` נקראת כשהמסך עולה (`OnAppearing`) — **לא** בבנאי, כי קריאה ל-`SecureStorage` היא אסינכרונית.

### הקוד: `ViewModels/SettingsViewModel.cs`

```csharp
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

    private bool CanSave()
    {
        return !IsLoading && !string.IsNullOrWhiteSpace(ApiKeyInput);
    }

    protected override void OnIsLoadingChanged()
    {
        ((Command)SaveCommand).ChangeCanExecute();
    }

    /// <summary>נקרא כשהמסך מופיע (OnAppearing).</summary>
    public async Task LoadAsync()
    {
        bool hasKey = await apiKeyService.HasKeyAsync();
        StatusMessage = hasKey ? "קיים מפתח שמור ✔" : "עדיין לא נשמר מפתח.";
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
            ApiKeyInput = string.Empty;          // לא משאירים את המפתח על המסך
            StatusMessage = "המפתח נשמר בהצלחה ✔";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"שמירת המפתח נכשלה: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
```

- `SaveCommand` הוא `Command` עם **CanExecute** אמיתי: אי אפשר לשמור מפתח ריק או באמצע שמירה.
- אחרי השמירה מנקים את `ApiKeyInput` - לא משאירים סוד על המסך.
- `SaveAsync` היא `public async Task` - כך הבדיקות יכולות לחכות לה (`await`).

## 5. SettingsPage

### תצוגת המסך (`SettingsPage`) — צילום מסך חי מאמולטור Android
![צילום מסך חי של SettingsPage מאמולטור Android](../Images/SettingsPage-live.png)

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             x:Class="MauiAiApp.Views.SettingsPage"
             x:DataType="vm:SettingsViewModel"
             Title="הגדרות">

    <VerticalStackLayout Padding="20" Spacing="12">
        <Label Text="מפתח Gemini API" Style="{StaticResource SubHeadline}" />
        <Label Text="המפתח נשמר בצורה מאובטחת במכשיר בלבד, ולא בקוד." />

        <Entry Placeholder="הדביקו כאן את המפתח"
               Text="{Binding ApiKeyInput}"
               IsPassword="True"
               FlowDirection="LeftToRight" />

        <Button Text="שמירה" Command="{Binding SaveCommand}" />

        <ActivityIndicator IsRunning="{Binding IsLoading}" IsVisible="{Binding IsLoading}" />
        <Label Text="{Binding StatusMessage}" />
        <Label Text="{Binding ErrorMessage}" TextColor="Red" IsVisible="{Binding HasError}" />
    </VerticalStackLayout>

</ContentPage>
```

- `IsPassword="True"` - המפתח לא מוצג.
- `FlowDirection="LeftToRight"` - מפתח הוא טקסט באנגלית, גם כשהאפליקציה מימין לשמאל.
- `x:DataType` - Binding מקומפל: שגיאות בשמות מאפיינים מתגלות בזמן קומפילציה.

ה-Page מקבל את ה-ViewModel בבנאי, וטוען את המצב ב-`OnAppearing` (לא בבנאי - אין עבודה אסינכרונית בבנאים):

```csharp
using MauiAiApp.ViewModels;

namespace MauiAiApp.Views;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsViewModel viewModel;

    // ה-ViewModel מגיע מ-Dependency Injection
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadAsync();
    }
}
```

## 6. רישום ב-DI (`MauiProgram.cs`) וב-`AppShell`

כזכור משלב 1, אנחנו מארגנים את הרישום ב-`MauiProgram.cs` באמצעות שלוש מתודות הרחבה (Extension Methods) ברורות על `MauiAppBuilder`:

```csharp
public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
{
    AiSettings aiSettings = new AiSettings();
    string? settingsError = aiSettings.Validate();
    if (settingsError is not null)
        throw new InvalidOperationException($"הגדרות AI לא תקינות: {settingsError}");

    builder.Services.AddSingleton(aiSettings);
    builder.Services.AddSingleton<ISecureStorage>(SecureStorage.Default);
    builder.Services.AddSingleton<IApiKeyService, ApiKeyService>();
    return builder;
}

public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
{
    builder.Services.AddTransient<SettingsViewModel>();
    return builder;
}

public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
{
    builder.Services.AddTransient<SettingsPage>();
    return builder;
}
```

### שתי הערות חשובות על השורה `AddSingleton<ISecureStorage>(SecureStorage.Default)`
1. **למה `AddSingleton` רגיל (בלי `TryAddSingleton`)?**
   אנחנו מעבירים ישירות את האובייקט הקיים `SecureStorage.Default` בתור ה-Singleton של הממשק `ISecureStorage`. אין צורך ב-`TryAddSingleton`, כי בבדיקות היחידה אנחנו יוצרים את `ApiKeyService` ישירות עם `new InMemorySecureStorage()` בלי לעבור דרך `MauiProgram`.
2. **מה אם תראו באינטרנט או בתיעוד `AddSingleton<ISecureStorage>(_ => SecureStorage.Default)`?**
   התו `_` (קו תחתון) נקרא ב-C# **Discard** ("משתנה לפח"). כשרושמים פונקציית Lambda ב-DI (`sp => ...`), ה-DI Container מעביר לה פרמטר מסוג `IServiceProvider`, וכאשר אנחנו לא צריכים להשתמש בו כלל — כותבים `_` כדי להגיד לקומפיילר ולקורא: *"הפרמטר הזה מגיע, אבל בכוונה אני מתעלם ממנו"*. במקרה שלנו אפשר פשוט להעביר את `SecureStorage.Default` ישירות בלי Lambda ובלי `_`!

### עדכון `AppShell.xaml` (מבנה ה-Flyout וצירוף מסך ההגדרות)

כדי לבנות כבר מהתחלה לקראת התצורה הסופית של האפליקציה (תפריט צד `Flyout` עם כותרת ממותגת וטאבים פנימיים שיתווספו בהדרגה בשלבים הבאים), מגדירים ב-`AppShell.xaml` את `FlyoutBehavior="Flyout"`, את `<Shell.FlyoutHeader>`, את קבוצת **"תכנון טיול"** (`MainPage`) ואת פריט הניווט **"הגדרות"** (`SettingsPage`):

```xml
<?xml version="1.0" encoding="UTF-8" ?>
<Shell
    x:Class="MauiAiApp.AppShell"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:local="clr-namespace:MauiAiApp"
    xmlns:views="clr-namespace:MauiAiApp.Views"
    FlowDirection="RightToLeft"
    FlyoutBehavior="Flyout"
    Title="TripPlanner AI">

    <Shell.FlyoutHeader>
        <VerticalStackLayout Padding="20,28,20,16"
                             Spacing="4"
                             BackgroundColor="{StaticResource Primary}">
            <Label Text="TripPlanner AI"
                   TextColor="White"
                   FontSize="22"
                   FontAttributes="Bold" />
            <Label Text="מדריך טיולים חכם (.NET MAUI)"
                   TextColor="{StaticResource Secondary}"
                   FontSize="13" />
        </VerticalStackLayout>
    </Shell.FlyoutHeader>

    <FlyoutItem Title="תכנון טיול" FlyoutDisplayOptions="AsSingleItem">
        <Tab Title="בית">
            <ShellContent Title="בית"
                          ContentTemplate="{DataTemplate local:MainPage}"
                          Route="MainPage" />
        </Tab>
    </FlyoutItem>

    <FlyoutItem Title="הגדרות" FlyoutDisplayOptions="AsSingleItem">
        <ShellContent Title="הגדרות מפתח API"
                      ContentTemplate="{DataTemplate views:SettingsPage}"
                      Route="SettingsPage" />
    </FlyoutItem>

</Shell>
```

בשלבים הבאים פשוט נוסיף עוד `<Tab>` פנימיים (כמו `AskTripPage` ו-`TripChatPage`) ועוד `<FlyoutItem>` ("כלים חכמים") בלי לשנות את שלד ה-`AppShell`.
מכיוון שהמסך וה-ViewModel רשומים ב-`RegisterViews` וב-`RegisterViewModels`, ה-Shell יוצר את `SettingsPage` דרך ה-DI ומזריק לו אוטומטית את `SettingsViewModel`.

## 7. הרצה
1. צרו מפתח ב-Google AI Studio (ראו המדריך הנלווה).
2. הריצו, עברו ללשונית **הגדרות**, הדביקו ושמרו.
3. סגרו ופתחו את האפליקציה - ההודעה "קיים מפתח שמור" מוכיחה שהמפתח נשמר במכשיר.

## 8. בדיקות - אילו Skip למחוק
1. `CompletedStep` ← `2`.
2. בקובץ `Step02/ApiKeyTests.cs` מחקו את כל ה-`Skip` של `"שלב 2 - דוגמה"` (8 בדיקות).
3. `dotnet test` - הכול ירוק.

שימו לב לקובץ `Fakes/InMemorySecureStorage.cs`: מימוש של `ISecureStorage` עם `Dictionary`. בזכותו הבדיקות רצות בלי מכשיר.

## משימת יישום · הצגת מפתח מוסתר ומחיקת מפתח

<div class="task" markdown="1">

**מה לבנות (בדומה לדוגמה):**

1. מחלקה סטטית `KeyMasker` בתיקיית `Services`:
   - קבוע `public const string NoKeyText = "אין מפתח";`
   - מתודה `public static string Mask(string? key)`:
     - `null` או ריק ← `NoKeyText`
     - 8 תווים או פחות ← `"••••"`
     - אחרת ← 4 התווים הראשונים + `"••••"` + 4 האחרונים (למשל `AIza••••abcd`).
2. ב-`SettingsViewModel`:
   - מאפיין `MaskedKey` (string, עם `OnPropertyChanged`).
   - ב-`LoadAsync` - לעדכן את `MaskedKey` לפי המפתח השמור.
   - מתודה `public async Task ClearKeyAsync()` שמוחקת את המפתח, מעדכנת `MaskedKey` ו-`StatusMessage`.
   - פקודה `ClearKeyCommand`.
3. ב-`SettingsPage` - Label שמציג את `MaskedKey` וכפתור "מחיקת מפתח".

**בדיקות:** הוסיפו `2` ל-`TaskSteps` (`<TaskSteps>2</TaskSteps>`), ומחקו את ה-`Skip` מכל הבדיקות בקובץ `Step02/ApiKeyTaskTests.cs` (6 בדיקות).

</div>

## שאלות לחשיבה
- למה ApiKeyService מקבל `ISecureStorage` ולא משתמש ב-`SecureStorage.Default`?
- איפה בפועל נשמר המפתח באנדרואיד? ובווינדוס?
- האם מפתח ב-SecureStorage מוגן מפני מי שמפרק את קובץ ה-APK? (רמז: אין בו מפתח בכלל.)
