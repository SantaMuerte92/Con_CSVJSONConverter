using Con_CSVJSONConverter.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Con_CSVJSONConverter.Services
{
    internal class CSVParserService
    {
        private const char Delimiter = ';';
        public async Task<List<Produkt>> ParseCSVAsync(string[] zeilen, IProgress<string> progress, CancellationToken token)
        {
            return await Task.Run(() =>
            {
                List<Produkt> produkte = new List<Produkt>();
                bool headergelesen = false;

                foreach (var zeile in zeilen)
                {
                    token.ThrowIfCancellationRequested();
                    if (string.IsNullOrWhiteSpace(zeile) || zeile.StartsWith("#"))
                    {
                        continue; // Leere Zeilen und Kommentare überspringen
                    }

                    if (!headergelesen)
                    {
                        headergelesen = true;
                        progress.Report("CSV-Header gelesen.");
                        continue; // Header überspringen
                    }

                    try
                    {
                        string[] parts = zeile.Split(Delimiter);

                        if (parts.Length != 5)
                        {
                            progress.Report($"Ungültige Zeile übersprungen: {zeile}");
                            continue; // Ungültige Zeile überspringen
                        }
                        Produkt produkt = new Produkt
                        {
                            ID = int.Parse(parts[0]),
                            Name = parts[1],
                            Preis = decimal.Parse(parts[2]),
                            Bestand = int.Parse(parts[3]),
                            Kategorie = parts[4]
                        };
                        produkte.Add(produkt);
                    }
                    catch (FormatException ex)
                    {
                        progress.Report($"Fehler beim Parsen der Zeile: {zeile}. Fehler: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        progress?.Report($"Fehler: {ex.Message}");
                    }
                }

                return produkte;
            }, token);
        }
    }
}
