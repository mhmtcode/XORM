# XORM

Kleine C#-Bibliothek für den Datenbankzugriff mit ADO.NET. Sie unterstützt **SQL Server** und **SQLite**.

## Funktionen

- Gemeinsame Schnittstelle `IConnect`
- Parametrisierte SQL-Abfragen
- Umwandlung von Abfrageergebnissen in typisierte Listen
- Synchrone und asynchrone Methoden
- Transaktionen (Begin, Commit, Rollback)
- Optionale Verschlüsselung mit `XormCrypt`

## Beispiel

```csharp
var db = new SqLite("Data Source=app.db");
db.Open_Connection();

db.Sql_Query("SELECT * FROM Kunden WHERE Id = @Id");
db.Add_Param("@Id", 1);
var kunde = db.Get_FirstorDefault<Kunde>();

db.Close_Connection();
db.Dispose();
```

## Technologien

- C# und .NET Framework 4.7.2
- ADO.NET
- System.Data.SQLite

## Status

Lernprojekt
