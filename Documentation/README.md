# SemanticLayer - תיעוד

התיקייה הזו מכילה הוראות התקנה, קונפיגורציה ושימוש לפרויקט SemanticLayer.

## דרישות התקנה

- .NET 8 SDK
- SQL Server (Express, LocalDB או גרסה מלאה של SQL Server)
- אופציונלי: כלי Entity Framework Core (dotnet-ef) לעדכון migrations

## הכנת בסיס הנתונים

שני סקריפטים של SQL מסופקים בתיקיית `/Database`:

- `CreateDatabase.sql` — יוצר שני מסדי נתונים: מסד מקור לדוגמה (`SourceSampleDB`) ומסד מטא־דאטה סמנטי (`SemanticLayerDB`) עם הסכימה שבה היישום משתמש.
- `InsertSampleData.sql` — מכניס נתוני דוגמה ריאליסטיים לשני מסדי הנתונים, כולל טבלאות מקור, טבלאות סמנטיות, עמודות סמנטיות ו־Semantic properties (שדות וירטואליים).

להפעלת הסקריפטים:

1. פתח את SQL Server Management Studio או השתמש ב‑sqlcmd / PowerShell.
2. הרץ את `CreateDatabase.sql` תחילה.
3. הרץ את `InsertSampleData.sql` כדי למלא את נתוני הדוגמה.

הערה: מחרוזת החיבור שבה היישום משתמש צריכה להצביע על `SemanticLayerDB` (או עדכן את הסקריפטים לשם מסד הנתונים שאתה מעדיף).

## קונפיגורציה

הגדר את מחרוזת החיבור למסד המטא־דאטה בקובץ `SemanticLayer.API/appsettings.Development.json` (או בקובץ הקונפיגורציה המתאים). דוגמה:

```
"ConnectionStrings": {
  "SemanticDb": "Server=localhost;Database=SemanticLayerDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

סקריפט `InsertSampleData.sql` מוסיף רשומת `Connections` שמצביעה על מסד המקור `SourceSampleDB`. עדכן את היישום או את הרשומה במידה ואתה משתמש בשרת שונה.

## הרצת היישום

מן שורת הפקודה בספריית השורש של הריפו הרץ:

```
dotnet restore
dotnet build
dotnet run --project SemanticLayer.API
```

ה‑API יאתחל; כברירת מחדל Swagger יהיה זמין ב־`https://localhost:5001/swagger` או `http://localhost:5000/swagger` (בדוק את הפלט בקונסול לפרטים).

## בדיקת המערכת

נסה את זרימת הפעולות הבאה דרך Swagger או curl:

1. ודא שטבלת `Connections` כוללת רשומה שמצביעה על מסד המקור שלך (הסקריפט לדוגמה יוצר אחת).
2. GET `/api/connections/{connectionId}/schema` — קריאת סכמת המקור עבור החיבור.
3. POST `/api/connections/{connectionId}/schema/import` — ייבוא הסכמה אל מסד המטא־דאטה.
4. GET `/api/connections/{connectionId}/tables/{schemaName}/{tableName}/columns` — קבלת עמודות מאוחדות הכוללות גם Properties וירטואליים.

דוגמאות Endpoints לבדיקה:
- `GET /api/connections` — רשימת החיבורים
- `GET /api/connections/{id}/schema` — קבלת סכמת המקור
- `POST /api/connections/{id}/schema/import` — ייבוא מטא־דאטה
- `GET /api/connections/{id}/tables/{schema}/{table}/columns` — עמודות מאוחדות + Properties

## דוגמאות מטא־דאטה

ראה את הקובץ `/Metadata/sample-semantic-model.json` עבור דוגמת מודל סמנטי ריאליסטית הכוללת Properties וירטואליים כגון `FullName` ו‑`CustomerAge`.

