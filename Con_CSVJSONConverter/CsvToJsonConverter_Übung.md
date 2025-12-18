# Übungsaufgabe: CSV zu JSON Batch-Konverter

## Lernziel

Nicht-blockierende Programmierung mit `async/await` und `Task.Run()` in einer praxisnahen Konsolenanwendung.

## Aufgabenstellung

### Szenario

Ein Unternehmen hat mehrere CSV-Dateien mit Produktdaten, die in das JSON-Format konvertiert werden sollen. Die Konvertierung soll asynchron erfolgen, sodass die Anwendung während der Verarbeitung reaktionsfähig bleibt und auf Benutzereingaben (z.B. Abbruch) reagieren kann.

### Funktionale Anforderungen

1. Die Anwendung liest alle CSV-Dateien aus einem Eingabeverzeichnis
2. Kommentarzeilen (beginnen mit `#`) werden ignoriert
3. Jede CSV-Datei wird in eine JSON-Datei konvertiert
4. Die JSON-Dateien werden im Ausgabeverzeichnis gespeichert
5. Der Fortschritt wird in der Konsole angezeigt
6. Die Verarbeitung kann jederzeit mit der `Escape`-Taste abgebrochen werden

### Kommandozeilenparameter

```
CsvToJsonConverter --in"<Eingabepfad>" [--out"<Ausgabepfad>"]
```

| Parameter | Beschreibung | Erforderlich |
|-----------|--------------|--------------|
| `--in"<Pfad>"` | Verzeichnis mit CSV-Dateien | Ja |
| `--out"<Pfad>"` | Verzeichnis für JSON-Dateien | Nein (Standard: Eingabeverzeichnis) |

### Beispielaufrufe

```
C:\MeinProjekt>CsvToJsonConverter --in"TestDaten" --out"TestDaten\Output"

C:\MeinProjekt>CsvToJsonConverter --in"C:\Daten\Import"

C:\MeinProjekt>CsvToJsonConverter --in "TestDaten" --out "TestDaten\Output"
```

## CSV-Format

### Struktur

```csv
# Kommentarzeile (wird ignoriert)
Id;Name;Preis;Kategorie;Bestand
1;Produktname;19.99;Kategorie;100
```

- **Trennzeichen:** Semikolon (`;`)
- **Kommentarzeichen:** `#` am Zeilenanfang
- **Dezimaltrennzeichen:** Punkt (`.`) für Preise

### Spalten

| Spalte | Typ | Beschreibung |
|--------|-----|--------------|
| Id | int | Eindeutige Produkt-ID |
| Name | string | Produktbezeichnung |
| Preis | decimal | Preis in Euro |
| Kategorie | string | Produktkategorie |
| Bestand | int | Lagerbestand |

## JSON-Ausgabeformat

```json
{
  "quelldatei": "Produkte.csv",
  "konvertiertAm": "2025-01-15T10:30:00",
  "anzahlDatensaetze": 10,
  "produkte": [
    {
      "id": 1,
      "name": "Laptop Pro 15",
      "preis": 1299.99,
      "kategorie": "Elektronik",
      "bestand": 45
    }
  ]
}
```

## Projektstruktur

```
CsvToJsonConverter/
├── Program.cs                      # Hauptprogramm, Kommandozeilen-Parsing
├── CsvToJsonConverter.csproj       # Projektdatei
├── Models/
│   ├── Produkt.cs                  # Datenmodell für ein Produkt
│   └── ExportResult.cs             # Datenmodell für JSON-Ausgabe
├── Services/
│   ├── CsvReaderService.cs         # Async: Datei lesen
│   ├── CsvParserService.cs         # Task.Run: CSV parsen
│   └── JsonWriterService.cs        # Async: JSON schreiben
└── TestDaten/
    ├── Produkte.csv                # Testdaten
    ├── Lagerbestand.csv            # Testdaten
    └── Sonderposten.csv            # Testdaten
```

## Technische Anforderungen

### Asynchrone Dateioperationen

Für Dateioperationen sollen die asynchronen Methoden aus `System.IO` verwendet werden:

```csharp
// Datei asynchron lesen
string[] zeilen = await File.ReadAllLinesAsync(pfad, token);

// Datei asynchron schreiben
await File.WriteAllTextAsync(pfad, inhalt, token);
```

### Rechenintensive Operationen mit Task.Run

Das Parsen der CSV-Daten soll in einem separaten Thread erfolgen, damit die Anwendung reaktionsfähig bleibt:

```csharp
List<Produkt> produkte = await Task.Run(() =>
{
    // CSV-Zeilen verarbeiten
    // ...
    return ergebnis;
}, token);
```

### Abbruchfunktion mit CancellationToken

Die Verarbeitung soll jederzeit abgebrochen werden können:

```csharp
private CancellationTokenSource cts;

// Abbruch anfordern
cts.Cancel();

// In der Verarbeitungsschleife prüfen
token.ThrowIfCancellationRequested();
```

### Fortschrittsmeldung mit IProgress&lt;T&gt;

Der Fortschritt soll über `IProgress<T>` an die Konsole gemeldet werden:

```csharp
Progress<string> progress = new Progress<string>(meldung =>
{
    Console.WriteLine(meldung);
});
```

## Erwartete Konsolenausgabe

```
CSV zu JSON Konverter
=====================

Eingabeverzeichnis: C:\MeinProjekt\TestDaten
Ausgabeverzeichnis: C:\MeinProjekt\TestDaten\Output

Drücke [Escape] zum Abbrechen.

Gefunden: 3 CSV-Datei(en)

[1/3] Produkte.csv
      Lese CSV-Datei...
      15 Zeilen gelesen
      Parse Daten...
      10 Produkte geparst
      Schreibe JSON-Datei...
      -> Produkte.json OK

[2/3] Lagerbestand.csv
      Lese CSV-Datei...
      18 Zeilen gelesen
      Parse Daten...
      12 Produkte geparst
      Schreibe JSON-Datei...
      -> Lagerbestand.json OK

[3/3] Sonderposten.csv
      Lese CSV-Datei...
      12 Zeilen gelesen
      Parse Daten...
      7 Produkte geparst
      Schreibe JSON-Datei...
      -> Sonderposten.json OK

Zusammenfassung:
  Verarbeitet: 3 Datei(en)
  Fehler:      0 Datei(en)
  Abgebrochen: 0 Datei(en)
  Dauer:       0.15 Sekunden
```

## Testanleitung

1. Projekt kompilieren:
   ```
   dotnet build --configuration Release
   ```

2. In das Ausgabeverzeichnis wechseln:
   ```
   cd bin\Release\net9.0
   ```

3. TestDaten-Ordner in das Release-Verzeichnis kopieren

4. Anwendung ausführen:
   ```
   CsvToJsonConverter --in"TestDaten"
   ```

   Mit separatem Ausgabeverzeichnis:
   ```
   CsvToJsonConverter --in"TestDaten" --out"Output"
   ```

## Hinweise zur Implementierung

### Klassendiagramm

```
┌─────────────────────────────────────────────────────────────────┐
│                         Program                                  │
│─────────────────────────────────────────────────────────────────│
│ - Main(args): Task                                              │
│ - VerarbeiteAlleDateienAsync(): Task                            │
│ - VerarbeiteDateiAsync(): Task                                  │
│ - UeberwacheTastaturAsync(): Task                               │
└─────────────────────────────────────────────────────────────────┘
                              │
          ┌───────────────────┼───────────────────┐
          ▼                   ▼                   ▼
┌─────────────────┐  ┌─────────────────┐  ┌─────────────────┐
│ CsvReaderService│  │ CsvParserService│  │JsonWriterService│
│─────────────────│  │─────────────────│  │─────────────────│
│ + ReadAsync()   │  │ + ParseAsync()  │  │ + WriteAsync()  │
└─────────────────┘  └─────────────────┘  └─────────────────┘
```

### Verarbeitungsablauf einer Datei

```csharp
private async Task VerarbeiteDateiAsync(string csvPfad, string jsonPfad, 
    IProgress<string> progress, CancellationToken token)
{
    // 1. CSV einlesen (async)
    string[] zeilen = await _csvReader.ReadAsync(csvPfad, token);

    // 2. CSV parsen (Task.Run)
    var produkte = await _csvParser.ParseAsync(zeilen, progress, token);

    // 3. JSON schreiben (async)
    await _jsonWriter.WriteAsync(produkte, Path.GetFileName(csvPfad), jsonPfad, token);
}
```

## Erweiterungsaufgaben

1. **Fehlerprotokoll:** Ungültige CSV-Zeilen in eine separate Log-Datei schreiben
2. **Parallele Verarbeitung:** Mehrere Dateien gleichzeitig mit `Task.WhenAll()` verarbeiten
3. **Konfiguration:** Trennzeichen aus Konfigurationsdatei lesen
4. **Fortschrittsbalken:** Prozentualen Fortschritt anzeigen
