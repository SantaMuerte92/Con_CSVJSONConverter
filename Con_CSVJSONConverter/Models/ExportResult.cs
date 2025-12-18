using System;
using System.Collections.Generic;
using System.Text;

namespace Con_CSVJSONConverter.Models
{
    internal class ExportResult
    {

        public string Quelldatei { get; set; }
        public DateTime KonvertiertAm { get; set; }
        public int AnzahlProdukte { get; set; }
        public List<Produkt> Produkte { get; set; }


        public ExportResult()
        {
            Produkte = new List<Produkt>();
            KonvertiertAm = DateTime.Now;
        }

    }
}
