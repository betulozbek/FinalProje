using FinalProje.Models;
using FinalProje.Services;

namespace FinalProje.Pages;

public partial class TodoPage : ContentPage
{
    FirebaseHelper firebaseHelper = new FirebaseHelper();

    public TodoPage()
    {
        InitializeComponent();
    }

    // Sayfa her ekrana geldiðinde (Geri dönüldüðünde de) çalýþýr
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadData();
    }

    private async Task LoadData()
    {
        // Yükleniyor göstergesini aç
        loading.IsVisible = true;
        loading.IsRunning = true;

        // LÝSTEYÝ ZORLA YENÝLEME (Refresh Sorunu Çözümü)
        // Önce kaynaðý boþaltýyoruz ki arayüz deðiþikliði algýlasýn
        todoList.ItemsSource = null;

        // Verileri Firebase'den çek
        var todos = await firebaseHelper.GetAllTodos();

        // Listeyi tekrar doldur
        todoList.ItemsSource = todos;

        // Yükleniyor göstergesini kapat
        loading.IsRunning = false;
        loading.IsVisible = false;
    }

    // Ekleme Sayfasýna Git
    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new TodoDetailPage());
    }

    // Düzenleme Sayfasýna Git
    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as ImageButton;
        var todo = button?.CommandParameter as TodoItem;

        if (todo != null)
        {
            await Navigation.PushAsync(new TodoDetailPage(todo));
        }
    }

    // Silme Ýþlemi (Onaylý)
    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as ImageButton; // ImageButton kullanýyorsan burasý ImageButton olmalý
        var todo = button?.CommandParameter as TodoItem;

        if (todo != null)
        {
            // Kullanýcýdan onay al
            bool answer = await DisplayAlertAsync("Silinsin mi?", "Bu görevi silmek istediðine emin misin?", "Evet", "Hayýr");

            if (answer)
            {
                await firebaseHelper.DeleteTodo(todo.Key);
                await LoadData(); // Listeyi yenile
            }
        }
    }

    // Checkbox Ýþaretlendiðinde Güncelle
    private async void OnCheckBoxChanged(object sender, CheckedChangedEventArgs e)
    {
        var checkBox = sender as CheckBox;
        var todo = checkBox?.BindingContext as TodoItem;

        if (todo != null)
        {
            // Yeni deðeri ata
            todo.IsDone = e.Value;

            // Veritabanýný güncelle
            await firebaseHelper.UpdateTodo(todo);
        }
    }
}