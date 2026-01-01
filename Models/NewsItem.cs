using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProje.Models
{
    public class NewsItem
    {
        public string Title { get; set; }       // Başlık
        public string Description { get; set; } // Özet/İçerik
        public string Link { get; set; }        // Haberin orjinal linki
        public string Thumbnail { get; set; }   // Haber resmi
        public string PubDate { get; set; }     // Tarih

        // Bu özellik JSON'dan gelen karmaşık veriyi düzeltmek için (Helper property)
        // Eğer resim yoksa varsayılan bir resim gösterir.
        public string DisplayImage => string.IsNullOrEmpty(Thumbnail) ? "news_placeholder.png" : Thumbnail;
    }

    // JSON API'den gelen ana yapı (Root object)
    public class NewsApiResponse
    {
        public string status { get; set; }
        public Feed feed { get; set; }
        public List<NewsItem> items { get; set; }
    }

    public class Feed
    {
        public string title { get; set; }
    }
}