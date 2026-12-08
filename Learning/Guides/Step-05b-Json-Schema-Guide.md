# נספח 5ב · מדריך מעשי ל-JSON Schema ופרומפטים לבניית סכמה

**נספח משלים למדריך 5** (`Step-05-Structured-Itinerary`) · **קהל יעד:** תלמידים שרוצים ליצור פלט מובנה (Structured Output) לפיצ'רים חדשים בפרויקט הבגרות.

---

## 1. מהי JSON Schema — ומה ההבדל בינה לבין JSON רגיל?

הרבה תלמידים מתבלבלים בהתחלה בין **JSON** לבין **JSON Schema**. ההבדל פשוט מאוד:

- **JSON רגיל** הוא **הנתונים עצמם** (למשל פעילות אחת ברומא: שעה `09:00`, מקום `"הקולוסיאום"`, עלות `20`).
- **JSON Schema** היא **התבנית (החוזה)** שמגדירה את החוקים שלפיהם ה-JSON חייב להיבנות: אילו שדות קיימים, מאיזה טיפוס כל שדה (`string`, `number`, `array` וכו'), אילו שדות הם חובה (`required`), ומה הטווח המותר.

> **אנלוגיה מעולם C#:**
> `JSON Schema` דומה ל**הגדרת מחלקה (`class`)** — היא מתארת את המבנה והטיפוסים.
> ה-`JSON` שהמודל מחזיר דומה ל**אובייקט (`new`)** — הנתונים הממשיים שממלאים את המבנה.

![אנטומיה של JSON Schema — מהסכמה לפלט ה-AI ולמחלקת C#](../Images/Step-05b-Json-Schema-Anatomy-overview.png)

---

## 2. אבני הבניין של JSON Schema (מילות המפתח החשובות)

כדי לבנות סכמה לכל מסך בפרויקט שלכם (שאלון טריוויה, תפריט תזונה, תוכנית אימונים, רשימת משימות וכו'), מספיק להכיר את הטבלה הזו:

| מילת מפתח | משמעות | דוגמה |
| :--- | :--- | :--- |
| `type` | הטיפוס המותר לשדה (`object`, `array`, `string`, `number`, `integer`, `boolean`) | `"type": "number"` |
| `properties` | רשימת השדות בתוך אובייקט והחוקים של כל שדה | `"time": { "type": "string" }` |
| `required` | רשימת שמות השדות ש**חובה** להחזיר (בלי זה המודל עלול לדלג על שדה!) | `["time", "place"]` |
| `items` | מתאר את המבנה של כל איבר בתוך מערך (`"type": "array"`) | `"items": { "type": "object", ... }` |
| `minItems` / `maxItems` | כמות מינימלית ומקסימלית של איברים במערך | `"minItems": 4, "maxItems": 4` |
| `minimum` / `maximum` | טווח ערכים מותר למספרים (למניעת עלויות שליליות או ציונים חריגים) | `"minimum": 0, "maximum": 100` |
| `enum` | רשימה סגורה של ערכים מותרים בלבד (מצוין לרמת קושי, קטגוריה או סטטוס) | `"enum": ["קל", "בינוני", "קשה"]` |
| `description` | הוראה קצרה למודל על הפורמט או השפה של השדה | `"שעה בפורמט HH:mm"` |

> **טיפ חשוב על `description`:** הוספת `"description"` קצר לכל שדה בתוך הסכמה עוזרת ל-AI לדייק בפורמט (למשל `"תיאור קצר בעברית עד 15 מילים"` או `"תאריך בפורמט YYYY-MM-DD"`) בלי להעמיס על הפרומפט הראשי.

---

## 3. איך יוצרים JSON Schema ב-.NET MAUI / C#? (3 דרכים)

### דרך א' — בנייה מפורשת עם `JsonObject` (כמו ב-`ItinerarySchema.cs` בשלב 5)
**מתי לבחור בה?** כשרוצים שליטה מלאה בכל מגבלה (`minItems`, `minimum`, `enum`) או כשפרמטר כמו מספר הפריטים (`activityCount`) נקבע בזמן ריצה.

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;

public static JsonElement CreateQuizSchema(int questionCount)
{
    var schema = new JsonObject
    {
        ["type"] = "object",
        ["properties"] = new JsonObject
        {
            ["topic"] = new JsonObject { ["type"] = "string" },
            ["questions"] = new JsonObject
            {
                ["type"] = "array",
                ["minItems"] = questionCount,
                ["maxItems"] = questionCount,
                ["items"] = new JsonObject
                {
                    ["type"] = "object",
                    ["properties"] = new JsonObject
                    {
                        ["question"] = new JsonObject { ["type"] = "string" },
                        ["difficulty"] = new JsonObject
                        {
                            ["type"] = "string",
                            ["enum"] = new JsonArray("קל", "בינוני", "קשה")
                        },
                        ["correctAnswer"] = new JsonObject { ["type"] = "string" }
                    },
                    ["required"] = new JsonArray("question", "difficulty", "correctAnswer")
                }
            }
        },
        ["required"] = new JsonArray("topic", "questions")
    };

    return JsonSerializer.SerializeToElement(schema);
}
```

### דרך ב' — גזירה אוטומטית ממחלקת C# עם `AIJsonUtilities`
חבילת `Microsoft.Extensions.AI` כוללת מחלקת עזר בשם `AIJsonUtilities` שיודעת לייצר `JsonElement` של סכמה ישירות מתוך מחלקת C# קיימת (כולל הערות `[Description("...")]` על השדות):

```csharp
using System.Text.Json;
using Microsoft.Extensions.AI;

JsonElement schema = AIJsonUtilities.CreateJsonSchema(typeof(TripItinerary));
string rawJson = await jsonService.GetJsonAsync(prompt, schema, "trip_itinerary");
```

- **יתרון:** אפס שכפול — שמות השדות תמיד תואמים למחלקת ה-C#.
- **חיסרון:** קשה יותר להגדיר אילוצים דינמיים כמו `minItems = activityCount` או `minimum = 0` בלי תוספות. לכן בשלב 5 למדנו קודם את דרך א' כדי להבין את המנגנון לעומק.

### דרך ג' — הדבקת סכמה כטקסט JSON גולמי (`"""..."""`)
אם כבר יש לכם סכמה קבועה שלא משתנה בזמן ריצה (למשל סכמה שיצרתם בעזרת AI), אפשר לשמור אותה כ-Raw String Literal ב-C# ולהמיר אותה ל-`JsonElement`:

```csharp
using System.Text.Json;

private const string RecipeSchemaJson = """
{
  "type": "object",
  "properties": {
    "title": { "type": "string" },
    "prepMinutes": { "type": "integer", "minimum": 1 },
    "ingredients": { "type": "array", "items": { "type": "string" } }
  },
  "required": ["title", "prepMinutes", "ingredients"]
}
""";

JsonElement schema = JsonDocument.Parse(RecipeSchemaJson).RootElement.Clone();
```

---

## 4. המלצות לפרומפטים ליצירת סכמה (תבניות מוכנות)

כשרוצים להיעזר בכלי AI (כמו Gemini או ChatGPT) כדי לתכנן סכמה לפיצ'ר חדש בפרויקט שלכם, **אל תבקשו רק "תן לי JSON Schema"** — בקשו ממנו לייצר באותה תשובה את **שלושת החלקים המתואמים**: (1) הסכמה, (2) מחלקות ה-C# עם `[JsonPropertyName]`, ו-(3) פעולת ה-`Parser` שמאמתת את הנתונים.

### תבנית 1 — יצירת סכמה + מודל C# מרעיון למסך חדש
> *"אני בונה מסך ב-.NET MAUI שמקבל מ-AI [תאר את הפיצ'ר, למשל: תוכנית אימון שבועית ל-3 ימים].*
> *צור עבורי:*
> *1. מחלקות C# עם `[JsonPropertyName]` ב-`camelCase`.*
> *2. מחלקה סטטית ב-C# (`JsonObject` מ-`System.Text.Json.Nodes`) שבונה JSON Schema תואמת עם `required` על כל השדות, אילוצי `minimum`/`maximum` ו-`enum` היכן שמתאים, ו-`description` קצר בעברית לכל שדה.*
> *3. פעולת `Parse(string rawJson)` שמפענחת עם `JsonSerializer.Deserialize` ומאמתת שאין שדות ריקים או ערכים לא חוקיים.*
> *ודא ששמות השדות בסכמה זהים תו-לתו ל-`[JsonPropertyName]`."*

### תבנית 2 — הפיכת מחלקת C# קיימת לסכמה
> *"הנה מחלקות ה-Model שכבר כתבתי בפרויקט .NET MAUI:*
> *[הדבק כאן את קוד ה-Models]*
> *כתוב עבורי פעולה סטטית `CreateSchema()` שמחזירה `JsonElement` (בעזרת `JsonObject` ו-`JsonSerializer.SerializeToElement`) התואמת בדיוק למחלקות האלו, כולל `required` ו-`description` קצר בעברית לכל שדה."*

### תבנית 3 — הקשחת סכמה קיימת שגורמת לשגיאות
> *"ה-AI לפעמים מחזיר לי שדות חסרים, ערכים לא אחידים או טקסט ארוך מדי במסך. הנה הסכמה הנוכחית שלי:*
> *[הדבק כאן את הסכמה]*
> *שפר אותה כך ש:*
> *- כל שדה חובה יופיע ב-`required`.*
> *- שדות בעלי ערכים קבועים יוגבלו בעזרת `enum`.*
> *- מספרים יקבלו `minimum` ו-`maximum` סבירים.*
> *- לכל שדה יהיה `description` קצר שמגדיר פורמט ושפה (עברית)."*

---

## 5. צ'ק-ליסט לטעויות נפוצות (וכיצד למנוע אותן)

| טעות נפוצה | מה יקרה בפועל? | איך מונעים? |
| :--- | :--- | :--- |
| שכחת `required` בסכמה | המודל עלול להחזיר אובייקט בלי חלק מהשדות (`null` ב-C#) | מוסיפים מערך `required` בכל רמת `object` בסכמה |
| חוסר התאמה באותיות (`cost` מול `estimatedCostUsd`) | `JsonSerializer.Deserialize` ישאיר את המאפיין על `0` או `""` בלי לזרוק שגיאה! | בודקים התאמה זהה תו-לתו בין הסכמה ל-`[JsonPropertyName]` |
| אין הגבלת `minItems` / `maxItems` | ביקשתם 4 כרטיסיות והמודל החזיר 12 או 0 | מגדירים במפורש `minItems` ו-`maxItems` במערך |
| סמיכה עיוורת על ה-AI בלי `Parser` | שגיאת ריצה ב-UI אם חזר JSON חלקי או מחרוזת ריקה | תמיד מעבירים את הפלט דרך `Parser.Parse(rawJson)` עם בדיקות ולידציה |

---

## 6. קריאה נוספת (מקורות רשמיים)

- [JSON Schema — מדריך רשמי למתחילים (צעד אחר צעד)](https://json-schema.org/learn/getting-started-step-by-step)
- [Google AI Studio — מדריך Structured Outputs](https://aistudio.google.com/docs/structured-output)
- [Microsoft Learn — סקירת Microsoft.Extensions.AI ו-Structured Output](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai)
