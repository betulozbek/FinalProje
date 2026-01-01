using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProje.Models
{
    public class WeatherCity
    {
        public string Name { get; set; } // Şehir Adı (Örn: BARTIN)

        // MGM Linkini ödevdeki formata göre oluşturan özellik
        public string ImageUrl
        {
            get
            {
                // Türkçe karakterleri İngilizceye çevir (Ödev kuralı)
                string formattedName = Name.ToUpper()
                    .Replace("Ç", "C")
                    .Replace("Ğ", "G")
                    .Replace("İ", "I")
                    .Replace("Ö", "O")
                    .Replace("Ş", "S")
                    .Replace("Ü", "U")
                    .Replace(" ", "");

                // MGM Widget Linki
                return $"https://www.mgm.gov.tr/sunum/tahmin-klasik-5070.aspx?m={formattedName}&basla=1&bitir=5&rC=111&rZ=fff";
            }
        }
    }
}