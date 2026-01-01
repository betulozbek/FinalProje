using FinalProje.Models;

namespace FinalProje.Pages;

public partial class NewsDetailPage : ContentPage
{
    private NewsItem _newsItem;

    public NewsDetailPage(NewsItem item)
    {
        InitializeComponent();
        _newsItem = item;

        // Verileri ekrana bas (Null kontrolü ile)
        if (item != null)
        {
            newsTitle.Text = item.Title;
            newsDate.Text = item.PubDate;
            newsDescription.Text = item.Description;
            newsImage.Source = item.Thumbnail;
        }
    }

    // Paylaþ Butonu
    private async void OnShareClicked(object sender, EventArgs e)
    {
        if (_newsItem == null) return;

        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Uri = _newsItem.Link,
            Title = _newsItem.Title
        });
    }

    // Tarayýcýda Aç Butonu
    private async void OnBrowserClicked(object sender, EventArgs e)
    {
        try
        {
            if (_newsItem != null && !string.IsNullOrEmpty(_newsItem.Link))
            {
                Uri uri = new Uri(_newsItem.Link);
                await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
            }
        }
        catch { }
    }
}