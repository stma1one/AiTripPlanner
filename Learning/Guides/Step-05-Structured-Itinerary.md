# מדריך 5 · פלט מובנה (JSON): מחולל מסלול יומי (`ItineraryPage`)

**Branch:** `step-05-structured-itinerary` · **ממשיך מ:** `step-04-chat-and-tools`
**דרך עבודה:** `ChatResponseFormat.ForJsonSchema` (`Microsoft.Extensions.AI`) + פענוח ואימות ב-`System.Text.Json`.

## המטרה והזרימה

**מה המשתמש מקבל בסוף השלב?**
מסך **"מסלול יומי" (`ItineraryPage`)**: המשתמש מקליד יעד (למשל *"רומא"*, *"טוקיו"* או *"אתונה"*), ו-`TripPlanner AI` מחזיר **לוח זמנים מובנה של 4 פעילויות** (שעה, מקום, תיאור ועלות משוערת בדולרים) שמוצג ככרטיסיות מסודרות ב-`CollectionView`.

![צילום מסך חי של ItineraryPage בסוף השלב](../Images/ItineraryPage-live.png)

**איך הזרימה עובדת (צעד אחר צעד)?**
1. המשתמש מזין יעד ולוחץ **"צור מסלול"**.
2. `ItineraryViewModel` בונה סכמת JSON (`ItinerarySchema.Create(4)`) וקורא ל-`IAiJsonService.GetJsonAsync(prompt, schema, "trip_itinerary")`.
3. `ChatClientJsonService` מגדיר `options.ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, schemaName)` ושולח ל-`IChatClient.GetResponseAsync`.
4. `ItineraryParser.Parse(rawJson)` ממיר את ה-JSON לאובייקט `TripItinerary` ומאמת שאין שדות ריקים או עלות שלילית.
5. הפעילויות נטענות ל-`ObservableCollection<ItineraryActivity>` ומוצגות ככרטיסיות במסך.

**מה בונים בפועל בשלב הזה?**
- `Models/ItineraryActivity.cs`, `Models/TripItinerary.cs`.
- `Helpers/ItinerarySchema.cs`, `Helpers/ItineraryParser.cs`.
- `Services/IAiJsonService.cs`, `Services/ChatClientJsonService.cs`.
- `ViewModels/ItineraryViewModel.cs`, `Views/ItineraryPage.xaml` + בדיקות `Step05/ItineraryTests.cs`.

---

## 1. המודלים, הסכמה (`ItinerarySchema`) והפענוח (`ItineraryParser`)

### לפני הקוד: מה עושים `[JsonPropertyName]`, `ForJsonSchema` ו-`ItineraryParser`?
- **`[JsonPropertyName("estimatedCostUsd")]`** מקשר בין שמות השדות ב-JSON (`camelCase`) למאפייני C# (`PascalCase`).
- **`ChatResponseFormat.ForJsonSchema(schema, schemaName)`** מכריח את המודל (ב-Gemini, OpenAI או Claude) להחזיר JSON נקי בלבד שתואם בדיוק לסכמה.
- **`ItineraryParser.Parse(rawJson)`** מפריד את הפענוח והאימות למחלקה עצמאית, כך שאפשר לבדוק אותו ב-`xunit.v3` מול JSON תקין ו-JSON שבור בלי אינטרנט.

```csharp
var chatClient = await chatClientFactory.GetChatClientAsync();
var options = ChatOptionsFactory.Create(settings);
options.ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, schemaName);

var response = await chatClient.GetResponseAsync(prompt, options, cancellationToken);
return response.Text ?? string.Empty;
```

### תצוגת המסך (`ItineraryPage`) — צילום מסך חי מאמולטור Android
![צילום מסך חי של ItineraryPage מאמולטור Android](../Images/ItineraryPage-live.png)

## שאלות בקרה
1. למה עדיף לעבוד עם `ChatResponseFormat.ForJsonSchema` במקום לפרסר טקסט חופשי עם `string.Split`?
2. למה חשוב לאמת את התוצאה ב-`ItineraryParser` גם כששלחנו JSON Schema?
