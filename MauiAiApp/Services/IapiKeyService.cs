using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAiApp.Services
{
	public interface IApiKeyService
	{
		Task<string?> GetKeyAsync();
		Task SaveKeyAsync(string apiKey);
		Task ClearKeyAsync();
		Task<bool> HasKeyAsync();
	}
}
