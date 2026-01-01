using FinalProje.Services;

namespace FinalProje.Pages;

public partial class RegisterPage : ContentPage
{
    FirebaseHelper firebaseHelper = new FirebaseHelper();

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        // 1. Validasyonlar (Kullanýcý Adý Kontrolü Eklendi)
        if (string.IsNullOrEmpty(regUsernameEntry.Text) ||
            string.IsNullOrEmpty(regEmailEntry.Text) ||
            string.IsNullOrEmpty(regPasswordEntry.Text))
        {
            await DisplayAlert("Hata", "Lütfen tüm alanlarý (Kullanýcý Adý dahil) doldurun.", "Tamam");
            return;
        }

        if (regPasswordEntry.Text != regConfirmPasswordEntry.Text)
        {
            await DisplayAlert("Hata", "Þifreler uyuþmuyor!", "Tamam");
            return;
        }

        // 2. Yükleniyor animasyonunu aç
        loadingIndicator.IsRunning = true;
        loadingIndicator.IsVisible = true;

        // 3. Firebase'e kayýt isteði at
        var token = await firebaseHelper.Register(regEmailEntry.Text, regPasswordEntry.Text);

        loadingIndicator.IsRunning = false;
        loadingIndicator.IsVisible = false;

        if (token != null)
        {
            // ÝPUCU: Ýleride bu kullanýcý adýný veritabanýna kaydetmek istersen burada yapabilirsin.
            // Þimdilik sadece kayýt iþlemini tamamlýyoruz.

            await DisplayAlert("Baþarýlý", $"Hoþ geldin {regUsernameEntry.Text}! Kayýt oluþturuldu, giriþ yapabilirsiniz.", "Tamam");
            await Navigation.PopAsync(); // Giriþ sayfasýna geri dön
        }
        else
        {
            await DisplayAlert("Hata", "Kayýt baþarýsýz. E-posta formatýný kontrol edin veya þifreniz çok kýsa (en az 6 karakter).", "Tamam");
        }
    }

    private async void OnLoginRedirectClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}