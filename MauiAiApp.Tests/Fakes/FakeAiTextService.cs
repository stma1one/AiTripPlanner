#if STEP03
using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

/// <summary>
/// שירות AI "מזויף": לא פונה לאינטרנט, מחזיר תשובה קבועה ושומר מה נשאל.
/// בזכות ה-interface אפשר להחליף את השירות האמיתי בזה - זה היתרון של DI בבדיקות.
/// </summary>
public class FakeAiTextService : IAiTextService
{
    public string Reply { get; set; } = "תשובה מזויפת";
    public Exception? ExceptionToThrow { get; set; }
    public List<string> Prompts { get; } = new();

    /// <summary>פעולה שרצה בזמן הקריאה (למשל כדי לבדוק IsLoading באמצע).</summary>
    public Action? DuringCall { get; set; }

    public Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default)
    {
        Prompts.Add(prompt);
        DuringCall?.Invoke();
        if (ExceptionToThrow is not null)
            return Task.FromException<string>(ExceptionToThrow);
        return Task.FromResult(Reply);
    }
}
#endif
