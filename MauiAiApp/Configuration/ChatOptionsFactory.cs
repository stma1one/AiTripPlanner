
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Configuration;

public static class ChatOptionsFactory
{
	public static ChatOptions Create(AiSettings settings, string? systemInstructionOverride =
	null)
	{
		ArgumentNullException.ThrowIfNull(settings);
		string instruction = systemInstructionOverride ?? settings.SystemInstruction;
		var options = new ChatOptions
		{
			Temperature = (float)settings.Temperature,
			MaxOutputTokens = settings.MaxOutputTokens
		};
		if (!string.IsNullOrWhiteSpace(instruction))
			options.Instructions = instruction;
		return options;
	}
}