using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAiApp.Services
{
	public class ApiKeyService : IApiKeyService
	{
		public const string StorageKey = "gemini_api_key";
		public const string EnvironmentVariableName = "GEMINI_API_KEY";
		private readonly ISecureStorage secureStorage;
		public ApiKeyService(ISecureStorage secureStorage)
		{
			this.secureStorage = secureStorage;
		}

public Func<string, string?> ReadEnvironmentVariable
		{
			get; set;
		} =
Environment.GetEnvironmentVariable;
		public async Task<string?> GetKeyAsync()
		{
			string? stored = await secureStorage.GetAsync(StorageKey);
			if (!string.IsNullOrWhiteSpace(stored))
				return stored;
			string? fromEnvironment = ReadEnvironmentVariable(EnvironmentVariableName);
			return string.IsNullOrWhiteSpace(fromEnvironment) ? null : fromEnvironment.Trim();
		}
		public async Task SaveKeyAsync(string apiKey)
		{
			if (string.IsNullOrWhiteSpace(apiKey))
				throw new ArgumentException("ריק המפתח.", nameof(apiKey));
			await secureStorage.SetAsync(StorageKey, apiKey.Trim());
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
}
