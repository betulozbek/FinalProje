using FinalProje.Services;
using FinalProje; // AppShell'e eriþmek için gerekli

namespace FinalProje.Pages;

public partial class LoginPage : ContentPage
{
    FirebaseHelper firebaseHelper = new FirebaseHelper();

    public LoginPage()
    {
        InitializeComponent();
    }

    // GÝRÝÞ YAP BUTONU
    private async void LoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(emailEntry.Text) || string.IsNullOrEmpty(passwordEntry.Text))
        {
            await DisplayAlert("Uyarý", "Lütfen e-posta ve þifre alanlarýný doldurunuz.", "Tamam");
            return;
        }

        try
        {
            // Firebase'den Token Ýste
            var token = await firebaseHelper.Login(emailEntry.Text, passwordEntry.Text);

            if (token != null)
            {
                await DisplayAlert("Baþarýlý", "Giriþ yapýldý. Yönlendiriliyorsunuz...", "Tamam");

                // Ana Menüye Geçiþ (Hata varsa burada yakalanacak)
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                await DisplayAlert("Hata", "Giriþ baþarýsýz! E-posta veya þifre hatalý.", "Tamam");
            }
        }
        catch (Exception ex)
        {
            // Hata olursa nedenini ekranda göster
            await DisplayAlert("Kritik Hata", $"Uygulama açýlýrken hata oluþtu:\n{ex.Message}", "Tamam");
        }
    }

    // KAYDOL YAZISINA TIKLAYINCA
    private async void GoToRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}