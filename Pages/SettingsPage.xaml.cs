namespace FinalProje.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();

        // Sayfa açýldýðýnda mevcut temayý kontrol et
        if (Application.Current.UserAppTheme == AppTheme.Dark)
        {
            themeSwitch.IsToggled = true;
        }
    }

    private void OnThemeSwitchToggled(object sender, ToggledEventArgs e)
    {
        if (e.Value)
        {
            // Switch AÇIK -> Koyu Tema
            Application.Current.UserAppTheme = AppTheme.Dark;
        }
        else
        {
            // Switch KAPALI -> Açýk Tema
            Application.Current.UserAppTheme = AppTheme.Light;
        }
    }
}