#if STEP05
using System.Runtime.CompilerServices;
using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeAiStreamingService : IAiStreamingService
{
    public List<string> Chunks { get; set; } = new() { "שלום ", "עולם", "!" };

    /// <summary>אחרי כמה חלקים "לעצור" ולחכות (כדי לבדוק ביטול).</summary>
    public int? PauseAfter { get; set; }

    public Exception? ExceptionToThrow { get; set; }

    public async IAsyncEnumerable<string> StreamAsync(string prompt, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (ExceptionToThrow is not null)
            throw ExceptionToThrow;

        for (int i = 0; i < Chunks.Count; i++)
        {
            if (PauseAfter == i)
                await Task.Delay(Timeout.Infinite, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();
            await Task.Yield();
            yield return Chunks[i];
        }
    }
}
#endif
