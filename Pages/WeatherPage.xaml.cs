using FinalProje.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace FinalProje.Pages;

public partial class WeatherPage : ContentPage
{
    public ObservableCollection<WeatherCity> Cities { get; set; } = new ObservableCollection<WeatherCity>();
    private string filePath = Path.Combine(FileSystem.AppDataDirectory, "saved_cities.json");

    public WeatherPage()
    {
        InitializeComponent();
        citiesList.ItemsSource = Cities;
        LoadCities();
    }

    private async void OnAddCityClicked(object sender, EventArgs e)
    {
        string rawCityName = cityEntry.Text?.Trim();

        if (string.IsNullOrEmpty(rawCityName))
        {
            await DisplayAlertAsync("Uyarý", "Lütfen bir þehir adý girin.", "Tamam");
            return;
        }

        // TÜRKÇE KARAKTER DÖNÜÞÜMÜ (PDF Ýsteri)
        string fixedCityName = ConvertTurkishToEnglish(rawCityName);

        // Listeye Ekle (Büyük harfle)
        var newCity = new WeatherCity { Name = fixedCityName.ToUpper() };
        Cities.Add(newCity);

        cityEntry.Text = "";
        await SaveCities();
    }

    // PDF Dikkat-1 Maddesi için Zorunlu Fonksiyon
    private string ConvertTurkishToEnglish(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        return input.Replace("ç", "c").Replace("Ç", "C")
                    .Replace("ð", "g").Replace("Ð", "G")
                    .Replace("ý", "i").Replace("Ý", "I")
                    .Replace("ö", "o").Replace("Ö", "O")
                    .Replace("þ", "s").Replace("Þ", "S")
                    .Replace("ü", "u").Replace("Ü", "U");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var cityToDelete = button?.CommandParameter as WeatherCity;

        if (cityToDelete != null)
        {
            bool answer = await DisplayAlertAsync("Sil", $"{cityToDelete.Name} þehri silinsin mi?", "Evet", "Hayýr");
            if (answer)
            {
                Cities.Remove(cityToDelete);
                await SaveCities();
            }
        }
    }

    private async Task SaveCities()
    {
        var json = JsonSerializer.Serialize(Cities);
        await File.WriteAllTextAsync(filePath, json);
    }

    private void LoadCities()
    {
        if (File.Exists(filePath))
        {
            try
            {
                var json = File.ReadAllText(filePath);
                var savedCities = JsonSerializer.Deserialize<ObservableCollection<WeatherCity>>(json);

                if (savedCities != null)
                {
                    Cities.Clear();
                    foreach (var city in savedCities) Cities.Add(city);
                }
            }
            catch { }
        }
        else
        {
            // Varsayýlan Þehirler
            Cities.Add(new WeatherCity { Name = "BARTIN" });
            Cities.Add(new WeatherCity { Name = "ANKARA" });
            Cities.Add(new WeatherCity { Name = "ISTANBUL" });
        }
    }
}