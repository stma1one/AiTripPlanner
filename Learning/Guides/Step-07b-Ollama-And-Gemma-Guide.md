# נספח 7ב · התקנת Ollama מקומי, מודלי Gemma של גוגל והרצה לטלפון

**נספח משלים למדריך 7** (`Step-07-Switching-Providers`) · **מטרה:** להריץ מודלי AI מקומית על המחשב בחינם וללא מפתח API בעזרת **Ollama**, להבין אילו מודלי **Gemma** מתאימים לכל שלב בקורס, ולענות על השאלה החשובה: **האם ואיך זה עובד על טלפון אנדרואיד?**

---

## 1. איפה רץ המודל? (תמונה כוללת לפני שמתקינים)

לפני ההתקנה, חשוב להבחין בין 3 מסלולי הרצה שונים באפליקציית `.NET MAUI`:

![השוואת 3 מסלולי הרצה ל-.NET MAUI — Ollama במחשב, Gemini בענן ו-Gemma על הטלפון](../Images/Step-07b-Ollama-And-Gemma-overview.png)

---

## 2. הורדה, התקנה והפעלה של Ollama (צעד אחר צעד)

### שלב א': הורדה והתקנה
1. היכנסו לאתר הרשמי: [ollama.com/download](https://ollama.com/download) והורידו את המתקין המתאים למערכת ההפעלה שלכם (**Windows**, **macOS** או **Linux**).
2. הריצו את קובץ ההתקנה (`OllamaSetup.exe` ב-Windows). בסיום ההתקנה:
   - פקודת ה-CLI `ollama` זמינה ב-PowerShell / Terminal.
   - שרת Ollama רץ אוטומטית ברקע (אייקון של למה במגש המערכת) ומאזין בפורט **`11434`**.

### שלב ב': אימות שההתקנה תקינה
פתחו **PowerShell** (או Terminal) והריצו:

```powershell
ollama --version
```

לאחר מכן פתחו בדפדפן את הכתובת `http://localhost:11434` — אם מופיע הטקסט **`Ollama is running`**, השרת המקומי פעיל ומוכן!

### שלב ג': הורדת מודל ובדיקה מהירה
הורידו מודל אחד לניסיון והריצו צ'אט קצר בטרמינל (ליציאה הקלידו `/bye`):

```powershell
# מודל Gemma 3 של גוגל (תומך עברית, JSON ותמונות — כ-3.3 GB)
ollama pull gemma3:4b
ollama run gemma3:4b

# או מודל קומפקטי עם תמיכה מובנית ב-Function Calling (שלב 4 — כ-2 GB)
ollama pull llama3.2
```

פקודות ניהול שימושיות נוספות:

| פקודה | תפקיד |
| :--- | :--- |
| `ollama list` | מציגה את כל המודלים שכבר הורדתם למחשב וגודלם |
| `ollama ps` | מציגה אילו מודלים טעונים כרגע בזיכרון (RAM / GPU) |
| `ollama rm <model>` | מוחקת מודל מהדיסק כדי לפנות מקום |

---

## 3. חיבור אפליקציית .NET MAUI ל-Ollama (Windows, אמולטור וטלפון)

במדריך 7 ראינו שמוסיפים חבילת `OllamaSharp` ומממשים `OllamaChatClientFactory` (אפס שינויים ב-ViewModels ובשירותים!).
**הפרט הקריטי ביותר** הוא כתובת ה-URL של השרת — היא משתנה לפי המכשיר שעליו האפליקציה רצה:

| איפה רצה אפליקציית ה-MAUI? | כתובת `OllamaEndpoint` | מה צריך להגדיר בנוסף? |
| :--- | :--- | :--- |
| **Windows (אותו מחשב)** | `http://localhost:11434` | כלום — עובד מיד! |
| **אמולטור Android** | `http://10.0.2.2:11434` | לאפשר HTTP מקומי באנדרואיד (`usesCleartextTraffic`) |
| **טלפון פיזי ברשת מקומית** | `http://<PC-LAN-IP>:11434` (למשל `192.168.1.25`) | להגדיר במחשב `OLLAMA_HOST=0.0.0.0:11434`, לפתוח פורט `11434` ב-Firewall, ולאפשר HTTP מקומי באנדרואיד |

> **למה `10.0.2.2` באמולטור Android?**
> בתוך האמולטור, `localhost` מצביע על האמולטור עצמו — לא על המחשב שלכם. אנדרואיד מקצה את הכתובת המיוחדת `10.0.2.2` כגשר ישיר אל `localhost` של המחשב המארח.

> **שימו לב ל-HTTP מקומי באנדרואיד (Cleartext):**
> אנדרואיד חוסם כברירת מחדל בקשות `http://` (לא מוצפנות). כדי להתחבר ל-Ollama המקומי בזמן פיתוח, מוסיפים `android:usesCleartextTraffic="true"` בתג `<application>` ב-`Platforms/Android/AndroidManifest.xml` (בפיתוח בלבד — בפרודקשן מול ענן תמיד עובדים ב-`https://`).

### דוגמה מהירה ל-`OllamaChatClientFactory` שמזהה אוטומטית פלטפורמה

```csharp
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace MauiAiApp.Services;

public class OllamaChatClientFactory : IChatClientFactory
{
    private readonly AiSettings settings;
    private readonly IChatClient cachedClient;

    public OllamaChatClientFactory(AiSettings settings)
    {
        this.settings = settings;

        string endpoint = DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:11434"
            : "http://localhost:11434";

        IChatClient rawClient = new OllamaApiClient(new Uri(endpoint), settings.Model);
        cachedClient = new ChatClientBuilder(rawClient)
            .UseFunctionInvocation()
            .Build();
    }

    public Task<IChatClient> GetChatClientAsync() => Task.FromResult(cachedClient);
    public void Invalidate() { }
}
```

---

## 4. מודלי Gemma של גוגל ב-Ollama — מה עובד ומה חשוב לדעת?

**Gemma** היא משפחת המודלים הפתוחים (Open Weights) של גוגל, המבוססת על אותו מחקר של **Gemini**, ומיועדת לרוץ מקומית בחינם על מחשבים אישיים ומכשירי קצה.

| תג מודל ב-Ollama | גודל משוער | RAM מומלץ | שלב 3 (טקסט) | שלב 4 (כלים / Tools) | שלב 5 (JSON) | שלב 6 (תמונה / Vision) |
| :--- | :--- | :--- | :---: | :---: | :---: | :---: |
| `gemma3:1b` | ~815 MB | 4–8 GB | ✅ | ❌ | ✅ | ❌ (טקסט בלבד) |
| `gemma3:4b` | ~3.3 GB | 8–16 GB | ✅ | ❌ (ראה הערה) | ✅ | ✅ |
| `gemma3:12b` | ~8.1 GB | 16 GB+ / GPU | ✅ | ❌ (ראה הערה) | ✅ | ✅ |
| `lukaspetrik/gemma3-tools:4b` | ~3.3 GB | 8–16 GB | ✅ | ✅ | ✅ | ✅ |
| `llama3.2` (`3b`) | ~2.0 GB | 8 GB | ✅ | ✅ | ✅ | ❌ |
| `qwen2.5:3b` | ~1.9 GB | 8 GB | ✅ | ✅ | ✅ | ❌ |
| `qwen2.5:7b` | ~4.7 GB | 16 GB | ✅ | ✅ | ✅ | ❌ |

> **הערה חשובה מאוד על `gemma3` ושלב 4 (`TravelTools`):**
> תגי `gemma3` הרשמיים ב-Ollama (`gemma3:4b`, `gemma3:12b`) תומכים מצוין בעברית, ב-JSON מובנה ובניתוח תמונות (**Vision — שלב 6**), אך **אינם כוללים תבנית Native Tool Calling** בברירת המחדל של Ollama.
> לכן, כדי להריץ גם את **שלב 4 (Function Calling)** מקומית, השתמשו ב-`llama3.2` / `qwen2.5:3b` / `qwen2.5:7b`, או בגרסת קהילה מותאמת של Gemma 3 עם תמיכת כלים כגון `ollama pull lukaspetrik/gemma3-tools:4b`.

> [!TIP]
> **טיפ להרצה חלקה על מחשב נייד רגיל (16 GB RAM ללא כרטיס מסך ייעודי):**
> כשמריצים Ollama מקומי במקביל ל-Visual Studio, מומלץ להריץ את אפליקציית ה-MAUI על **Windows** (או על **טלפון אנדרואיד פיזי**) במקום לפתוח אמולטור אנדרואיד במקביל. האמולטור לבדו תופס כ-3–4 GB RAM — ובלעדיו מודלי 3B–4B (כמו `llama3.2`, `qwen2.5:3b` או `gemma3:4b`) רצים חלק ויציב גם על מעבד (CPU) בלבד.

---

## 5. האם Gemma / Ollama יעבדו *ישירות על הטלפון* (בלי מחשב ובלי אינטרנט)?

כאן חשוב להפריד בין **Ollama** לבין **Gemma**:

### א. האם Ollama רץ ישירות על טלפון אנדרואיד?
**לא.** Ollama הוא שרת Desktop (Windows / macOS / Linux). אי אפשר "להתקין Ollama בתוך ה-APK של אפליקציית ה-MAUI".
עם זאת, כמו שראינו בסעיף 3, אפליקציית ה-MAUI שרצה על טלפון אנדרואיד **כן** יכולה לדבר עם Ollama שרץ על המחשב שלכם באותה רשת Wi-Fi (או דרך `10.0.2.2` באמולטור).

### ב. האם מודלי Gemma של גוגל יכולים לרוץ *ישירות על הטלפון* (On-Device AI)?
**כן — בהחלט!** גוגל פיתחה גרסאות קלות של **Gemma** (כגון `Gemma 3 1B` ו-`Gemma 3n E2B`) במיוחד להרצה מקומית (On-Device) על סמארטפונים אנדרואיד ו-iOS, **ללא אינטרנט, ללא שרת וללא עלות API**.

איך עושים זאת בפועל ב-.NET MAUI? קיימות שתי דרכים טכניות:
1. **Google AI Edge — MediaPipe LLM Inference / LiteRT-LM:** המנוע הרשמי של גוגל לטלפונים (טוען קובץ `.task` או `.litertlm` ומאיץ על GPU/NPU של הטלפון). מכיוון שה-SDK הרשמי כתוב ב-Kotlin/Java, ב-.NET MAUI עוטפים אותו ב-`Platforms/Android/` ומחברים אותו לממשק C# (`IChatClient`).
2. **ONNX Runtime (`Microsoft.ML.OnnxRuntime`):** חבילת NuGet טהורה ל-C#/.NET שיודעת לטעון מודלים מקומיים בפורמט ONNX ישירות בתוך MAUI בלי לכתוב קוד Kotlin/Java.

### ג. מתי כדאי On-Device ומתי עדיף Gemini / Ollama? (המלצה פדגוגית)

| שיקול | Gemini בענן (שלבים 1–6) | Ollama על המחשב (שלב 7) | Gemma ישירות בטלפון (On-Device) |
| :--- | :--- | :--- | :--- |
| **מורכבות מימוש ב-MAUI** | נמוכה (NuGet אחד) | נמוכה (`OllamaSharp`) | גבוהה (Native/ONNX + הורדת קובץ מודל) |
| **גודל הורדה לטלפון** | 0 MB | 0 MB (יושב במחשב) | **1–2.5 GB** למכשיר |
| **ביצועים על טלפון בינוני** | מהיר מאוד | תלוי במחשב | איטי (2–5 מילים/שנייה ב-CPU) וצורך הרבה RAM |
| **תמיכה בכלים + Vision + JSON** | מלאה ✅ | מלאה (במודל מתאים) ✅ | חלקית (מוגבל במודלים קטנים) |
| **למי זה מתאים?** | **לכל התלמידים ולפרויקט הבגרות** | לתרגול חינמי בכיתה/בבית ללא מפתח | **הרחבת מצטיינים** לפרויקט אופליין |

---

## 6. קישורים רשמיים להעמקה
- [Ollama — הורדה ורשימת מודלים רשמית](https://ollama.com/download)
- [Ollama Library — משפחת מודלי Gemma 3](https://ollama.com/library/gemma3)
- [Google AI for Developers — Gemma מודלים פתוחים](https://ai.google.dev/gemma)
- [Google AI Edge — הרצת LLM מקומית על אנדרואיד (LiteRT / MediaPipe)](https://ai.google.dev/edge/mediapipe/solutions/genai/llm_inference/android)
