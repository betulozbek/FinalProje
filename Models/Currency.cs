using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProje.Models
{
    public class Currency
    {
        public string Name { get; set; }      // Örn: ABD DOLARI
        public string Buying { get; set; }    // Alış Fiyatı
        public string Selling { get; set; }   // Satış Fiyatı
        public string Change { get; set; }    // Değişim Oranı (%0.5 gibi)
        public string Direction { get; set; } // Artış mı azalış mı? (Görsel için)
        public string Type { get; set; }      // Döviz, Altın vb.
    }
}