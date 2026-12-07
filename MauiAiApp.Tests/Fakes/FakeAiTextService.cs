using System.Runtime.CompilerServices;
using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeAiTextService : IAiTextService
{
    public string NextResponse { get; set; } = "המלצה לטיול ברומא";
    public List<string> StreamChunks { get; set; } = new() { "רומא ", "היא ", "מדהימה!" };
    public Exception? ExceptionToThrow { get; set; }

    public Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default)
    {
        if (ExceptionToThrow is not null)
            throw ExceptionToThrow;
        return Task.FromResult(NextResponse);
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (ExceptionToThrow is not null)
            throw ExceptionToThrow;

        foreach (string chunk in StreamChunks)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Yield();
            yield return chunk;
        }
    }
}
