using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAiApp.Configuration;

public class AiSettings
{
	public const string DefaultModel = "gemini-flash-latest";
	public string Model { get; set; } = DefaultModel;
	public double Temperature { get; set; } = 0.7;
	public int MaxOutputTokens { get; set; } = 1024;

	public string SystemInstruction
	{
		get; set;
	} = ";\".ענה/י בעברית ברורה, מעשית וקצרה .) (TripPlanner AIאת/ה מדריך/ת טיולים חכם/ה וידידותי/ת\"\r\n";
	public int MaxHistoryMessages { get; set; } = 20;

	public string? Validate()
	{
		if (string.IsNullOrWhiteSpace(Model))
			 return ".חובה לבחור מודל";
		if (Temperature < 0 || Temperature > 2)
			return "MaxOutputTokens 0-חייב להיות גדול מ.";
if (MaxHistoryMessages < 2)
			return "MaxHistoryMessages 2 .חייב להיות לפחות" ;
return null;
	}
	public bool IsValid => Validate() is null;


}
