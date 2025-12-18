using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Con_CSVJSONConverter.Models;

namespace Con_CSVJSONConverter.Services
{
    internal class JSONWriterService
    {
        public async Task WriteAsync(List<Produkt> produkte, string quelldatei, string zielpfad, CancellationToken token)
        {
            try
            {
                ExportResult result = new ExportResult
                {
                    Quelldatei = quelldatei,
                    KonvertiertAm = DateTime.Now,
                    AnzahlProdukte = produkte.Count,
                    Produkte = produkte
                };
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };

                string jsonString = JsonSerializer.Serialize(result, options);


                await File.WriteAllTextAsync(zielpfad, jsonString, Encoding.UTF8, token);
            }
            catch (OperationCanceledException)
            {
                throw new OperationCanceledException("Der Schreibvorgang wurde abgebrochen.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Fehler beim Schreiben der JSON-Datei: {ex.Message}");
            }
        }













    }
}
