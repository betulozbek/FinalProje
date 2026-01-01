using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProje.Models
{
    public class TodoItem
    {
        public string Key { get; set; }       // Firebase'in verdiği eşsiz ID
        public string Title { get; set; }     // Başlık
        public string Detail { get; set; }    // Detay
        public DateTime Date { get; set; }    // Tarih ve Saat
        public bool IsDone { get; set; }      // Yapıldı mı?

        // Ekranda göstermek için yardımcı özellikler
        public string DateString => Date.ToShortDateString();
        public string TimeString => Date.ToShortTimeString();
        public string StatusColor => IsDone ? "#4CAF50" : "#F48FB1"; // Yeşil veya Pembe
        public string StatusIcon => IsDone ? "check_circle.png" : "circle_pink.png";
    }
}