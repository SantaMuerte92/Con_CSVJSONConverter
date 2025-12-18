using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Con_CSVJSONConverter.Services
{
    internal class CSVReaderService 
    {
        public async Task<string[]> ReadCSVAsync(string pfad, CancellationToken token)
        {
            try
            {
                string[] zeilen = await File.ReadAllLinesAsync(pfad, Encoding.UTF8, token); 
                return zeilen;
            }
            catch (OperationCanceledException)
            {
                throw new OperationCanceledException("Der Lesevorgang wurde abgebrochen.");
            }
            catch (Exception ex)
            { throw new Exception($"Fehler beim Lesen der CSV-Datei: {ex.Message}"); }

        }
    }
}
