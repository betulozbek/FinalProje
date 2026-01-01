using FinalProje.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace FinalProje.Pages;

public partial class CurrencyPage : ContentPage
{
    public ObservableCollection<Currency> Currencies { get; set; } = new ObservableCollection<Currency>();

    public CurrencyPage()
    {
        InitializeComponent();
        currencyList.ItemsSource = Currencies;
        LoadData();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadData();
    }

    private async Task LoadData()
    {
        loadingIndicator.IsRunning = true;
        loadingIndicator.IsVisible = true;
        currencyList.IsVisible = false;

        try
        {
            string url = "https://finans.truncgil.com/today.json";
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
            string jsonResponse = await client.GetStringAsync(url);

            var data = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonResponse);

            Currencies.Clear();

            foreach (var key in data.Keys)
            {
                if (key == "Update_Date") continue; // Sadece tarih verisini atla

                // --- ARTIK FİLTRE YOK, HER ŞEYİ EKLE ---
                var valueElement = (JsonElement)data[key];

                string displayName = key.Replace("-", " ").Replace("_", " ").ToUpper();
                string type = "Döviz";

                // Tipleri Belirle
                if (displayName.Contains("ALTIN")) type = "Altın";
                else if (displayName.Contains("GUMUS") || displayName.Contains("PLATIN")) type = "Maden";
                else if (displayName.Contains("BTC") || displayName.Contains("ETH") || displayName.Contains("COIN")) type = "Kripto";

                try
                {
                    string alis = valueElement.GetProperty("Alış").ToString();
                    string satis = valueElement.GetProperty("Satış").ToString();
                    string degisim = valueElement.GetProperty("Değişim").ToString();

                    Currencies.Add(new Currency
                    {
                        Name = displayName,
                        Buying = alis,
                        Selling = satis,
                        Change = "%" + degisim,
                        Type = type,
                        Direction = degisim.Contains("-") ? "▼" : "▲"
                    });
                }
                catch { continue; }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", "Veriler alınamadı: " + ex.Message, "Tamam");
        }
        finally
        {
            loadingIndicator.IsRunning = false;
            loadingIndicator.IsVisible = false;
            currencyList.IsVisible = true;
        }
    }
}