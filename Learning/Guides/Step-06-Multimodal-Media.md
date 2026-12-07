# מדריך 6 · ניתוח תמונה, שמע ווידאו (Multimodal `DataContent` — `LandmarkScannerPage`)

**Branch:** `step-06-multimodal-media` · **ממשיך מ:** `step-05-structured-itinerary`
**דרך עבודה:** `new DataContent(bytes, mimeType)` בתוך `Microsoft.Extensions.AI.ChatMessage` + `FilePicker`.

## המטרה והזרימה

**מה המשתמש מקבל בסוף השלב?**
מסך **"זיהוי מדיה" (`LandmarkScannerPage`)**: המשתמש בוחר **תמונה** (של אתר תיירות, שלט רחוב או תפריט), **קובץ שמע** (הקלטת מדריך) או **וידאו קצר** — וה-AI מזהה ומסביר את התוכן בעברית!

![צילום מסך חי של LandmarkScannerPage בסוף השלב](../Images/LandmarkScannerPage-live.png)

**איך הזרימה עובדת (צעד אחר צעד)?**
1. המשתמש לוחץ **"בחר תמונה"** או **"בחר קול / וידאו"**.
2. `MauiMediaPickerService` (מאחורי הממשק `IMediaPickerService`) פותח את `FilePicker.Default.PickAsync`, קורא את הבתים של הקובץ ומזהה את ה-`MimeType` (`image/jpeg`, `image/png`, `audio/mpeg`, `video/mp4`).
3. המשתמש לוחץ **"נתח עם AI"** (`AnalyzeCommand`, שפעיל רק אחרי שנבחר קובץ).
4. `ChatClientMediaService` בונה הודעת `Microsoft.Extensions.AI.ChatMessage` שמכילה **שני חלקים ביחד**:
   - `new TextContent(prompt)` — השאלה/הנחיה של המשתמש.
   - `new DataContent(media.Bytes, media.MimeType)` — קובץ המדיה עצמו!
5. ההודעה נשלחת ל-`IChatClient.GetResponseAsync(...)`, והניתוח חוזר ומוצג במסך.

**מה בונים בפועל בשלב הזה?**
- `Models/MediaAttachment.cs`.
- `Services/IMediaPickerService.cs`, `Services/MauiMediaPickerService.cs`.
- `Services/IAiMediaService.cs`, `Services/ChatClientMediaService.cs`.
- `ViewModels/LandmarkScannerViewModel.cs`, `Views/LandmarkScannerPage.xaml` + בדיקות `Step06/MediaAnalyzerTests.cs`.

---

## 1. איך שולחים תמונה / שמע / וידאו דרך `Microsoft.Extensions.AI`?

### לפני הקוד: מה זה `DataContent`?
ב-`Microsoft.Extensions.AI`, כל `ChatMessage` יכול להכיל מערך של `AIContent` — למשל טקסט (`TextContent`) יחד עם קובץ בינארי (`DataContent`).
היופי הוא שאותן 5 שורות קוד עובדות **בדיוק אותו הדבר** עבור תמונה (`image/jpeg`), שמע (`audio/mpeg`) או וידאו (`video/mp4`):

```csharp
var message = new AiChatMessage(
    AiChatRole.User,
    new AIContent[]
    {
        new TextContent(prompt),
        new DataContent(media.Bytes, media.MimeType)
    });

var response = await chatClient.GetResponseAsync(new[] { message }, options, cancellationToken);
return response.Text ?? string.Empty;
```

### תצוגת המסך (`LandmarkScannerPage`) — צילום מסך חי מאמולטור Android
![צילום מסך חי של LandmarkScannerPage מאמולטור Android](../Images/LandmarkScannerPage-live.png)

## שאלות בקרה
1. למה עטפנו את `FilePicker.Default` בתוך `IMediaPickerService` במקום לקרוא לו ישירות מ-`LandmarkScannerViewModel`?
2. איזה פרמטר ב-`DataContent` אומר ל-Gemini האם הקובץ שנשלח הוא תמונה, שמע או וידאו?
