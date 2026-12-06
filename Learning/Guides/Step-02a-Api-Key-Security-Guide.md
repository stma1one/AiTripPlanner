# מדריך נלווה · ניהול מפתח API: דרכים ואבטחה

## למה זה כל כך חשוב
מפתח API הוא כמו **סיסמה + כרטיס אשראי**. מי שמחזיק בו יכול להשתמש במכסה שלכם, ובחשבון בתשלום - לחייב אתכם.
בוטים סורקים את GitHub כל הזמן ומוצאים מפתחות **תוך דקות** מרגע ה-push.

> כלל ברזל: **מפתח לא נכתב בקוד, לא נכנס ל-git, ולא נשלח בצ'אט או במייל.**

## איך משיגים מפתח Gemini
1. נכנסים ל-Google AI Studio: https://aistudio.google.com/api-keys
2. **Create API key** (בוחרים פרויקט או יוצרים חדש).
3. מעתיקים את המפתח ושומרים אותו במקום בטוח (מנהל סיסמאות).
4. במסלול החינמי יש מגבלות קצב (Rate limits). אם מקבלים שגיאה 429 - מחכים ומנסים שוב.

## הטעות הנפוצה

```csharp
// ❌ לעולם לא!
var client = new Client(apiKey: "AIzaSyD....");
```

גם אם מוחקים את השורה בקומיט הבא - המפתח **נשאר בהיסטוריה של git**. הפתרון היחיד: לבטל (Revoke) את המפתח ב-AI Studio וליצור חדש.

ועוד דבר: כל מה שנמצא בתוך קובץ האפליקציה (APK / IPA / EXE) - **אפשר לחלץ**. גם קובץ `appsettings.json` שנארז באפליקציה, וגם מחרוזת מוצפנת שהמפתח לפענוח שלה נמצא באותה אפליקציה.

## הדרכים - השוואה

| דרך | איפה המפתח | מתאים ל | אבטחה |
|---|---|---|---|
| קוד מקור | בקובץ cs | אף פעם | ❌ דולף ל-git ולאפליקציה |
| קובץ JSON שנארז באפליקציה | בתוך ה-APK | אף פעם לאפליקציה מופצת | ❌ ניתן לחילוץ |
| משתנה סביבה `GEMINI_API_KEY` | במחשב המפתח | פיתוח ובדיקות במחשב (Windows/Mac) | ✔ לא ב-git, אבל לא קיים בטלפון |
| קובץ סודות מקומי ב-`.gitignore` | בדיסק המפתח | פיתוח, בעיקר כלי שורת פקודה | ✔ לא ב-git (אם ה-gitignore נכון!) |
| **SecureStorage** (מה שבנינו) | Keychain / Keystore / DPAPI במכשיר | אפליקציה שבה כל משתמש מזין מפתח משלו (BYOK) | ✔✔ מוצפן במכשיר, לא באפליקציה |
| **שרת מתווך (Backend Proxy)** | רק בשרת | אפליקציה אמיתית למשתמשים | ✔✔✔ המפתח לא מגיע למכשיר בכלל |
| Ephemeral tokens | טוקן קצר-חיים שהשרת מנפיק | Live API, אפליקציות בזמן אמת | ✔✔✔ |

### 1. משתנה סביבה (פיתוח)
ה-SDK עצמו יודע לקרוא את `GEMINI_API_KEY` אם יוצרים `new Client()` בלי מפתח. ב-`ApiKeyService` שלנו זה ה-fallback כשאין מפתח שמור.

```powershell
# Windows (PowerShell) - נשמר למשתמש
setx GEMINI_API_KEY "המפתח-שלכם"
# פתחו מחדש את Visual Studio אחרי הפקודה
```

```bash
# macOS / Linux
export GEMINI_API_KEY="המפתח-שלכם"
```

> באמולטור אנדרואיד או בטלפון אין את משתני הסביבה של המחשב - שם משתמשים במסך ההגדרות.

### 2. SecureStorage (מה שבנינו בשלב 2)
`SecureStorage` של MAUI שומר ערכים מוצפנים:

| פלטפורמה | איפה |
|---|---|
| Android | EncryptedSharedPreferences עם מפתח ב-Android Keystore |
| iOS / Mac | Keychain |
| Windows | DPAPI |

המשתמש מדביק את המפתח **שלו** במסך ההגדרות. מתאים לפרויקט כיתתי: כל תלמיד משתמש במפתח האישי שלו, ואף מפתח לא נמצא ב-repository.

הערה לאנדרואיד: במצב גיבוי אוטומטי (Auto Backup), ערכים מוצפנים עלולים לא להיות קריאים אחרי שחזור. הפתרון המקובל: לכבות גיבוי ל-SecureStorage, או פשוט לבקש מהמשתמש להזין שוב - כמו שעושה מסך ההגדרות שלנו.

### 3. שרת מתווך (לאפליקציה אמיתית)
המכשיר פונה **לשרת שלכם** (למשל ASP.NET Core Minimal API), והשרת - שבו המפתח נמצא כמשתנה סביבה - פונה ל-Gemini.
יתרונות: המפתח לא במכשיר, אפשר להגביל כמה כל משתמש שולח, אפשר לסנן תוכן ולהחליף ספק בלי לעדכן את האפליקציה.

```plantuml
@startuml
actor User
participant "MAUI App" as App
participant "Your Server\n(key in env var)" as Server
participant "Gemini API" as Gemini
User -> App : question
App -> Server : POST /ask (user token)
Server -> Gemini : GenerateContent (API key)
Gemini --> Server : answer
Server --> App : answer
@enduml
```

בזכות ה-DI, המעבר לשרת מתווך הוא **מימוש חדש של `IAiTextService`** (שקורא ל-HttpClient) - בלי לשנות אף ViewModel.

## רשימת בדיקה לפני כל push

- [ ] אין מפתח בקוד: חפשו `AIza` בכל הפרויקט.
- [ ] `.gitignore` כולל `secrets.json`, `appsettings.Development.json`, `.env`.
- [ ] `git status` לא מציג קבצי סודות.
- [ ] אם מפתח דלף - **Revoke מיד** ב-AI Studio, ואז יצירת מפתח חדש.

## מה עושים אם מפתח כבר נכנס ל-git
1. מבטלים את המפתח ב-AI Studio (זה הצעד החשוב ביותר).
2. יוצרים מפתח חדש ושומרים אותו נכון.
3. רק אז - אם צריך - מנקים את ההיסטוריה (`git filter-repo`). ניקוי בלי ביטול לא מספיק: ייתכן שמישהו כבר העתיק.

## מקורות
- SecureStorage ב-MAUI: https://learn.microsoft.com/dotnet/maui/platform-integration/storage/secure-storage
- מפתחות Gemini: https://ai.google.dev/gemini-api/docs/api-key
- Google Gen AI .NET SDK (משתני סביבה): https://googleapis.github.io/dotnet-genai/
