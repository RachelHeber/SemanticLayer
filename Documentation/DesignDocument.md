# SemanticLayer - מסמך תכנון

## סקירת המערכת

SemanticLayer היא שירות מטא־דאטה שמאפשר העשרת מטא־דאטה עבור אובייקטים פיזיים בבסיסי נתונים (טבלאות ועמודות) ותומך גם ב־Properties וירטואליים (שדות עסקיים/מחושבים) שלא בהכרח קיימים פיזית במסד המקור. השירות מספק API לקריאת סכמת מקור, ייבוא וסנכרון עם המטא־דאטה, ניהול טבלאות/עמודות/Properties והחזרת מבט מאוחד שממזג עמודות פיזיות עם המידע המקורי והמטא-דאטה.

## תיאור הארכיטקטורה

המערכת בנויה במודל שכבות:

- API Layer (SemanticLayer.API)
  - Controllers של ASP.NET Core שמחשפים Endpoints ו‑Swagger.
- Business/Application Layer (SemanticLayer.BL)
  - Services שמבצעים את התזמור: ConnectionService (קורא סכמת מקור, ממזג ומחזיר מבטים מאוחדים) ו‑SemanticService (CRUD למטא־דאטה ו‑Properties).
- Data Access Layer (SemanticLayer.DAL)
  - Repository (IConnectionRepository / ConnectionRepository) ו‑EF Core DbContext (SemanticDbContext) שאחראים על אחסון המטא־דאטה ב‑SQL Server.
- Database Layer
  - SQL Server מאחסן את המטא־דאטה בסכימת `semantic`; מסדי המקור הם נפרדים (הסקריפטים מדגימים יצירת SourceSampleDB).

### תרשים ארכיטקטורה

```mermaid
graph LR
	Client[Client / Swagger]
	API[SemanticLayer.API]
	BL[Business Layer]
	DAL[Data Access Layer]
	SQL[SQL Server]

	Client --> API
	API --> BL
	BL --> DAL
	DAL --> SQL
	BL -->|reads source schema via SchemaService| SourceDB[Source Database]

```

## הסבר על מודל הנתונים

- טבלאות מקור (Source tables): טבלאות פיזיות במסד המקור (למשל `SourceSampleDB.dbo.Customers`) עם עמודות פיזיות כגון `Id`, `FirstName`, `LastName`, `BirthDate` וכו'.
- טבלאות סמנטיות (Semantic tables): מאוחסנות ב‑`semantic.SemanticTables` ומצביעות על Connection וסכימה/שם טבלה במסד המקור. מכילות מטא־דאטה עסקי כמו BusinessName, Description, Category, Visible ותאריכי יצירה/עדכון.
- עמודות סמנטיות (Semantic columns): מאוחסנות ב‑`semantic.SemanticColumns` ומצביעות על SemanticTable; מספקות מטא־דאטה ברמת העמודה: ColumnName, BusinessName, Description, DataTypeHint, Ordinal, Visible.
- Properties וירטואליים: מאוחסנים ב‑`semantic.SemanticProperties`. לכל Property יש EntityType (למשל `SemanticTable` או `SemanticColumn`), EntityId (מזהה הישות הסמנטית), PropertyName ו‑PropertyValue. Properties מייצגים שדות עסקיים/וירטואליים שאולי לא קיימים פיזית במסד המקור (למשל `FullName`, `CustomerAge`, `DisplayName`).

### יחסים בין עמודות פיזיות ו‑Properties

- העמודות הפיזיות נחשבות מקור האמת למבנה הפיזי של טבלאות המקור.
- עמודות סמנטיות מעשירות עמודות פיזיות; המיפוי מבוצע לפי ColumnName (case‑insensitive) עבור כל SemanticTable.
- Properties הם אובייקטים סמנטיים נפרדים ויכולים להיות מקושרים לטבלאות או לעמודות באמצעות (EntityId). Property יכול להתקיים גם ללא עמודה פיזית מקבילה.

## תהליך הסנכרון

1. התחברות למסד המקור
   - רשומת Connection מכילה מחרוזת חיבור ש־SchemaService יכול להשתמש בה כדי לגשת למסד המקור.
2. קריאת מטא־דאטה של סכמת המסד
   - SchemaService קורא את סכמת המקור ומחזיר רשימת DatabaseTableInfo ו‑DatabaseColumnInfo שמתארות טבלאות ועמודות.
3. מיזוג עמודות מקור עם מטא־דאטה סמנטית
   - ConnectionService.ImportSchemaAsync משווה בין טבלאות המקור ל־SemanticTables ו‑SemanticColumns קיימים, מעדכן שדות מטא־דאטה (שומר שדות עסקיים שהוזנו בידי המשתמש), מוסיף עמודות סמנטיות חדשות ומסיר עמודות/טבלאות שלא קיימות עוד במקור.
   - הייבוא מעדכן DataTypeHint ו‑Ordinal אך אינו מצפה לשנות BusinessName/Description/Visible אלא אם הוחרגו על‑ידי המשתמש.
4. Properties וירטואליים
   - Properties נשמרים בנפרד ותהליך הייבוא אינו משנה אותם. ניתן להוסיף אותם דרך ה‑SemanticService.
5. החזרת מבט מאוחד
   - GetUnifiedColumnsAsync מחזיר אוסף יחיד שמכיל תחילה את העמודות הפיזיות בסדר המקור (עם המיזוג של עמודות סמנטיות), ולאחר מכן Properties וירטואליים כשורות נפרדות עם דגל `IsProperty` 값을 true.

## החלטות תכנוניות מרכזיות

- ארכיטקטורת שכבות: מפצל אחריות, מקל על בדיקות ונותן אפשרות להחליף רכיבים (למשל Repository או SchemaService) בקלות.
- הפרדת המטא־דאטה ממסדי המקור: נמנע משינוי במקור ומאפשר שליטה נפרדת על חיי המטא־דאטה.
- העמודות הפיזיות נשארות מקור האמת למבנה, כדי למנוע אי־התאמות שבהן המטא־דאטה מצביע על מבנה שלא קיים בפועל.

## הנחות

- מסד המקור זמין ונגיש מהריצה של היישום ויש הרשאות לקריאת סכמת המסד.
- EntityType הוא מחרוזת פשוטה (למשל `SemanticTable`, `SemanticColumn`).
- Properties הם זוגות שם/ערך קטנים, לא בלובים גדולים.

## מגבלות

- אין ממשק ניהול GUI בפרויקט (רק API).
- אין מנוע ביטויים לחישוב Properties מורכבים; Properties הם ערכים פשוטים.
- התמיכה כיום מתמקדת ב‑SQL Server; הוספת ספקים נוספים דורשת הרחבת SchemaService.

## שיפורים עתידיים

- תמיכה במסדי מקור מרובים וניהול חיבורי connection pooling.
- גרסאות ומעקב שינויים (audit log) למטא־דאטה.
- הרשאות מבוססות תפקידים לפעולות על המטא־דאטה.
- הוספת semantic tables (ולא רק columns כפי שיש עכשיו)