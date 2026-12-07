#if STEP03
using System.Runtime.CompilerServices;
using MauiAiApp.Configuration;
using MauiAiApp.Services;
using MauiAiApp.Tests.Step02;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step03;

internal sealed class FakeAiTextService : IAiTextService
{
    public string NextResponse { get; set; } = "המלצה לטיול ברומא";
    public List<string> StreamChunks { get; set; } = new() { "רומא ", "היא ", "מדהימה!" };
    public Exception? ExceptionToThrow { get; set; }

    public Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default)
    {
        if (ExceptionToThrow is not null) throw ExceptionToThrow;
        return Task.FromResult(NextResponse);
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (ExceptionToThrow is not null) throw ExceptionToThrow;
        foreach (string chunk in StreamChunks)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Yield();
            yield return chunk;
        }
    }
}

public class AskTripTests
{
    [Fact]
    public async Task GeminiChatClientFactory_WhenNoApiKey_ThrowsMissingApiKeyException()
    {
        var factory = new GeminiChatClientFactory(new FakeApiKeyService(), new AiSettings());

        await Assert.ThrowsAsync<MissingApiKeyException>(() => factory.GetChatClientAsync());
    }

    [Fact]
    public void AskTripViewModel_WhenPromptEmpty_CannotSubmit()
    {
        var vm = new AskTripViewModel(new FakeAiTextService());

        Assert.False(vm.AskCommand.CanExecute(null));
        Assert.False(vm.StreamCommand.CanExecute(null));

        vm.Prompt = "מה לראות בפריז?";
        Assert.True(vm.AskCommand.CanExecute(null));
        Assert.True(vm.StreamCommand.CanExecute(null));
    }

    [Fact]
    public async Task AskAsync_WhenServiceSucceeds_SetsAnswerAndClearsLoading()
    {
        var fake = new FakeAiTextService { NextResponse = "הקולוסיאום ומזרקת טרווי" };
        var vm = new AskTripViewModel(fake) { Prompt = "רומא" };

        await vm.AskAsync();

        Assert.Equal("הקולוסיאום ומזרקת טרווי", vm.Answer);
        Assert.False(vm.IsLoading);
        Assert.False(vm.HasError);
    }

    [Fact]
    public async Task StreamAsync_JoinsChunksAndCountsThem()
    {
        var fake = new FakeAiTextService { StreamChunks = new() { "יום 1: ", "לובר. ", "יום 2: אייפל." } };
        var vm = new AskTripViewModel(fake) { Prompt = "פריז" };

        await vm.StreamAsync();

        Assert.Equal("יום 1: לובר. יום 2: אייפל.", vm.Answer);
        Assert.Equal(3, vm.ChunkCount);
        Assert.False(vm.IsLoading);
    }

    [Fact]
    public async Task AskAsync_WhenMissingKeyThrown_ShowsFriendlyHebrewError()
    {
        var fake = new FakeAiTextService { ExceptionToThrow = new MissingApiKeyException() };
        var vm = new AskTripViewModel(fake) { Prompt = "לונדון" };

        await vm.AskAsync();

        Assert.True(vm.HasError);
        Assert.Contains("מפתח API", vm.ErrorMessage);
        Assert.False(vm.IsLoading);
    }
}
#else
namespace MauiAiApp.Tests.Step03;

public class AskTripTests
{
    private const string Reason = "ממתין לשלב 3: עדכנו CompletedStep ל-3 בקובץ MauiAiApp.Tests.csproj";

    [Fact(Skip = Reason)] public void GeminiChatClientFactory_WhenNoApiKey_ThrowsMissingApiKeyException() { }
    [Fact(Skip = Reason)] public void AskTripViewModel_WhenPromptEmpty_CannotSubmit() { }
    [Fact(Skip = Reason)] public void AskAsync_WhenServiceSucceeds_SetsAnswerAndClearsLoading() { }
    [Fact(Skip = Reason)] public void StreamAsync_JoinsChunksAndCountsThem() { }
    [Fact(Skip = Reason)] public void AskAsync_WhenMissingKeyThrown_ShowsFriendlyHebrewError() { }
}
#endif
