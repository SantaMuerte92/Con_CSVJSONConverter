using Con_CSVJSONConverter.Services;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Con_CSVJSONConverter
{
    internal class Program
    {
        private static CancellationTokenSource cts;
        private static CSVReaderService csvReaderService;
        private static CSVParserService csvParserService;
        private static JSONWriterService jsonWriterService;
        private static int verarbeiteteProdukte = 0;
        private static int fehler = 0;
        private static int abgebrocheneVorgange = 0;

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("CSV zu JSON Konverter.");
            Console.WriteLine("----------------------\n");

            if (!ParseArgumente(args, out string quellpfad, out string zielpfad))
            {
                ZeigeHilfe();
                return;
            }

            if (!Directory.Exists(quellpfad))
            {
                Console.WriteLine($"Der Quellpfad '{quellpfad}' existiert nicht.");
                return;
            }
            if (!Directory.Exists(zielpfad))
            {
                Console.WriteLine($"Der Zielpfad '{zielpfad}' existiert nicht.");
                return;
            }

            Console.WriteLine($"Quellpfad: {quellpfad}");
            Console.WriteLine($"Zielpfad: {zielpfad}");
            Console.WriteLine("\n Drücke [ESC] zum Abbrechen. \n");

            csvParserService = new CSVParserService();
            csvReaderService = new CSVReaderService();
            jsonWriterService = new JSONWriterService();
            cts = new CancellationTokenSource();

            _ = Task.Run(UeberwacheTastaturAsync);

            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            { await VerarbeiteAlleDateienAsync(quellpfad, zielpfad); }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Vorgang abgebrochen.");
            }
            finally 
            {
                stopwatch.Stop();
                cts.Cancel();
            }


            Console.WriteLine("\nZusammenfassung:");
            Console.WriteLine($"Verarbeitete Produkte: {verarbeiteteProdukte} Dateien");
            Console.WriteLine($"Fehler: {fehler} Dateien ");
            Console.WriteLine($"Abgebrochene Vorgänge: {abgebrocheneVorgange} Dateien");
            Console.WriteLine($"Gesamtzeit: {stopwatch.Elapsed.TotalSeconds:F2} Sekunden"); }

        private static async Task VerarbeiteAlleDateienAsync(string quellpfad, string zielpfad)
        {
            string[] csvDateien = Directory.GetFiles(quellpfad, "*.csv");
            if (csvDateien.Length == 0)
            {
                Console.WriteLine("Keine CSV-Dateien im Quellverzeichnis gefunden.");
                return;
            }
            Console.WriteLine($"Gefundene CSV-Dateien: {csvDateien.Length}\n");

            IProgress<string> progress = new Progress<string>(meldung =>
            {
                Console.WriteLine(meldung);
            });

            for (int i = 0; i < csvDateien.Length; i++)
            {
                string quellDatei = csvDateien[i];
                string dateiName = Path.GetFileNameWithoutExtension(quellDatei);
                string zielDatei = Path.Combine(zielpfad, dateiName + ".json");
                Console.WriteLine($"\nVerarbeite Datei {i + 1} von {csvDateien.Length}: {quellDatei}");

                try
                {
                    await VerarbeiteDateiAsync(quellDatei, zielDatei, progress, cts.Token);
                    verarbeiteteProdukte++;
                }
                catch (OperationCanceledException)
                {
                    abgebrocheneVorgange++;
                    throw;
                }
                catch (Exception ex)
                {

                    progress.Report($"Fehler bei der Verarbeitung der Datei: {ex.Message}");
                    fehler++;
                }

                Console.WriteLine();
            }
        }

        private static async Task VerarbeiteDateiAsync(string quellDatei, string zielDatei, IProgress<string> progress, CancellationToken token)
        {
            progress.Report("Lese CSV-Datei...");
            string[] zeilen = await csvReaderService.ReadCSVAsync(quellDatei, token);
            progress.Report($"{zeilen.Length} Zeilen gelesen.");

            progress.Report("Parsen der CSV-Daten...");
            var produkte = await csvParserService.ParseCSVAsync(zeilen, progress, token);
            progress.Report($"{produkte.Count} Produkte geparst.");

            progress.Report("Schreibe JSON-Datei...");
            await jsonWriterService.WriteAsync(produkte, Path.GetFileName(quellDatei), zielDatei, token);
            progress.Report("JSON-Datei erfolgreich geschrieben.");
        }


        private static async Task UeberwacheTastaturAsync()
        {
            await Task.Run(() =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape)
                    {
                        cts.Cancel();
                        Console.WriteLine("\nAbbruch wird eingeleitet...");
                        break;
                    }
                    Thread.Sleep(100);
                }
            });
        }

        private static bool ParseArgumente(string[] args, out string quellpfad, out string zielpfad)
        {
            quellpfad = null;
            zielpfad = null;

            foreach (var arg in args)
            {
                if (arg.StartsWith("--in"))
                {
                    quellpfad = arg.Substring(4).Trim('"');
                }
                else if (arg.StartsWith("--out"))
                {
                    zielpfad = arg.Substring(5).Trim('"');
                }
            }

            if (string.IsNullOrWhiteSpace(quellpfad))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(zielpfad))
            {
                zielpfad = quellpfad;

            }
            return true;
        }
        private static void ZeigeHilfe()
        {
            Console.WriteLine("Verwendung:");
            Console.WriteLine("  CsvToJsonConverter --in\"<Eingabepfad>\" [--out\"<Ausgabepfad>\"]\n");
            Console.WriteLine("Parameter:");
            Console.WriteLine("  --in\"<Pfad>\"   Verzeichnis mit CSV-Dateien (erforderlich)");
            Console.WriteLine("  --out\"<Pfad>\"  Verzeichnis für JSON-Dateien (optional)\n");
            Console.WriteLine("Beispiele:");
            Console.WriteLine("  CsvToJsonConverter --in\"TestDaten\"");
            Console.WriteLine("  CsvToJsonConverter --in\"TestDaten\" --out\"TestDaten\\Output\"");
        }






    }
    }

