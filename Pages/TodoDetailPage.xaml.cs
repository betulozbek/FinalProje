using FinalProje.Models;
using FinalProje.Services;

namespace FinalProje.Pages;

public partial class TodoDetailPage : ContentPage
{
    FirebaseHelper firebaseHelper = new FirebaseHelper();
    TodoItem _todoToEdit;

    public TodoDetailPage()
    {
        InitializeComponent();
    }

    public TodoDetailPage(TodoItem todo)
    {
        InitializeComponent();
        _todoToEdit = todo;

        titleEntry.Text = todo.Title;
        detailEntry.Text = todo.Detail;
        datePicker.Date = todo.Date.Date;
        timePicker.Time = todo.Date.TimeOfDay;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(titleEntry.Text))
        {
            await DisplayAlertAsync("Hata", "Baþlýk boþ olamaz.", "Tamam");
            return;
        }

        // DÜZELTME BURADA: (DateTime) ve (TimeSpan) ekleyerek zorunlu dönüþtürme yaptýk.
        // Hata veren "Nullable" sorunu böyle çözülür.
        DateTime selectedDate = (DateTime)datePicker.Date;
        TimeSpan selectedTime = (TimeSpan)timePicker.Time;

        DateTime finalDateTime = selectedDate.Add(selectedTime);

        if (_todoToEdit == null)
        {
            await firebaseHelper.AddTodo(titleEntry.Text, detailEntry.Text, finalDateTime);
        }
        else
        {
            _todoToEdit.Title = titleEntry.Text;
            _todoToEdit.Detail = detailEntry.Text;
            _todoToEdit.Date = finalDateTime;

            await firebaseHelper.UpdateTodo(_todoToEdit);
        }

        await Navigation.PopAsync();
    }
}