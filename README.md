# יישום AI · ‎.NET MAUI + Google Gen AI

פרויקט לימוד, שלב אחר שלב, לשילוב Gemini באפליקציית ‎.NET MAUI ‏(‎.NET 10) עם Dependency Injection, מחלקת הגדרות נפרדת, מפתח API מחוץ לקוד, ופרויקט בדיקות מלא.

## השלבים (branches)

| Branch | נושא |
|---|---|
| `main` | פרויקט נקי + כל המדריכים + בדיקות (הכול Skip חוץ מ-Smoke) |
| `step-01-configuration` | Google.GenAI, `AiSettings`, `AddAiServices()` |
| `step-02-api-key` | מפתח ב-SecureStorage + מסך הגדרות |
| `step-03-first-request` | `GenerateContentAsync` - שאלה ותשובה |
| `step-04-chat` | צ'אט עם היסטוריה |
| `step-05-streaming` | `GenerateContentStreamAsync` + עצירה |
| `step-06-structured-output` | חידון כ-JSON לפי סכמה |
| `step-07-ichatclient-tools` | `IChatClient` + Function Calling + החלפת מימוש ב-DI |

כל branch מצטבר וכולל את המסמכים עד אותו שלב.

## איפה מה
- `Learning/Guides/` - המדריכים (Markdown)
- `Docs/` - אותם מדריכים כ-PDF
- `Docs/architecture/` - ERD ו-Class Diagram ‏(PDF, PNG, ומקור PlantUML)
- `.agents/` - ה-skill ‏`maui-k12-baton-workflow` במצב Code

## התחלה מהירה
```bash
git checkout main
dotnet workload install maui
dotnet test MauiAiApp.Tests      # 1 עובר (Smoke), כל השאר Skipped
```
ואז: `Docs/Step-00-Overview.pdf`.

> המפתח לא נמצא בקוד. ראו `Docs/Step-02a-Api-Key-Security-Guide.pdf`.
