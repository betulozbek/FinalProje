using FinalProje.Pages;

namespace FinalProje;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // BU SATIR EKLENMELİ: Siyah ekranı engeller, hep aydınlık modda açar
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new LoginPage()));
    }
}