using FinalProje.Models;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace FinalProje.Pages;

public partial class NewsPage : ContentPage
{
    private bool _isBusy = false;
    private bool _navigating = false;

    private static readonly HttpClient client = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    private readonly Dictionary<string, string> categories = new()
    {
        { "Manşet", "https://www.trthaber.com/manset_articles.rss" },
        { "Son Dakika", "https://www.trthaber.com/sondakika_articles.rss" },
        { "Ekonomi", "https://www.trthaber.com/ekonomi_articles.rss" },
        { "Spor", "https://www.trthaber.com/spor_articles.rss" },
        { "Bilim", "https://www.trthaber.com/bilim_teknoloji_articles.rss" },
        { "Sağlık", "https://www.trthaber.com/saglik_articles.rss" },
        { "Dünya", "https://www.trthaber.com/dunya_articles.rss" }
    };

    public NewsPage()
    {
        InitializeComponent();

        if (!client.DefaultRequestHeaders.Contains("User-Agent"))
        {
            client.DefaultRequestHeaders.Add(
                "User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64)"
            );
        }

        categoryList.ItemsSource = categories.Keys.ToList();

        Loaded += async (_, __) =>
        {
            await LoadNews(categories["Manşet"]);
        };
    }

    private async void OnCategoryChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isBusy) return;
        if (e.CurrentSelection.Count == 0) return;

        string selectedCategory = e.CurrentSelection[0].ToString();
        if (!categories.ContainsKey(selectedCategory)) return;

        await LoadNews(categories[selectedCategory]);
    }

    private async Task LoadNews(string rssUrl)
    {
        if (_isBusy) return;
        _isBusy = true;

        // 🔒 UI KİLİT
        categoryList.IsEnabled = false;
        newsList.IsEnabled = false;

        loadingIndicator.IsVisible = true;
        loadingIndicator.IsRunning = true;
        newsList.IsVisible = false;

        try
        {
            string xmlString = await client.GetStringAsync(rssUrl);
            if (string.IsNullOrWhiteSpace(xmlString)) return;

            var newsItems = new List<NewsItem>();
            XDocument doc = XDocument.Parse(xmlString);

            foreach (var item in doc.Descendants("item").Take(20))
            {
                var news = new NewsItem
                {
                    Title = item.Element("title")?.Value ?? "Başlıksız",
                    Link = item.Element("link")?.Value ?? "",
                    PubDate = item.Element("pubDate")?.Value ?? ""
                };

                string rawDescription = item.Element("description")?.Value ?? "";

                var imgMatch = Regex.Match(
                    rawDescription,
                    "<img.+?src=[\"'](.+?)[\"']",
                    RegexOptions.IgnoreCase | RegexOptions.Compiled
                );

                news.Thumbnail = imgMatch.Success
                    ? imgMatch.Groups[1].Value
                    : "https://www.trthaber.com/static/images/trt-haber-logo.png";

                string cleanText = Regex.Replace(rawDescription, "<.*?>", string.Empty);
                cleanText = System.Net.WebUtility.HtmlDecode(cleanText);

                if (cleanText.Length > 120)
                    cleanText = cleanText[..120] + "...";

                news.Description = cleanText;

                newsItems.Add(news);
            }

            newsList.ItemsSource = newsItems;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", ex.Message, "Tamam");
        }
        finally
        {
            loadingIndicator.IsRunning = false;
            loadingIndicator.IsVisible = false;
            newsList.IsVisible = true;

            categoryList.IsEnabled = true;
            newsList.IsEnabled = true;

            _isBusy = false;
        }
    }

    // ✅ TEK VE GÜVENLİ TIKLAMA
    private async void OnNewsTapped(object sender, TappedEventArgs e)
    {
        if (_isBusy || _navigating) return;

        if (e.Parameter is not NewsItem news) return;

        _navigating = true;
        await Navigation.PushAsync(new NewsDetailPage(news));
        _navigating = false;
    }
}
