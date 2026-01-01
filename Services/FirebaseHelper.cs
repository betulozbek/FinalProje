using Firebase.Auth;
using Firebase.Database;
using Firebase.Database.Query;
using FinalProje.Models; // TodoItem modelini görebilmesi için bu gerekli
using System.Linq;

namespace FinalProje.Services
{
    public class FirebaseHelper
    {
        // Senin API Anahtarın
        private const string ApiKey = "AIzaSyD_4xy9MPIZApg3_CYfLw7JMVy2RWleo3s";

        // Senin Veritabanı URL'in
        private const string BaseUrl = "https://odev3-9178a-default-rtdb.firebaseio.com/";

        FirebaseAuthProvider authProvider;
        FirebaseClient firebaseClient;

        public FirebaseHelper()
        {
            authProvider = new FirebaseAuthProvider(new FirebaseConfig(ApiKey));
            firebaseClient = new FirebaseClient(BaseUrl);
        }

        #region Authentication (Giriş ve Kayıt)

        // Kayıt Olma Fonksiyonu
        public async Task<string> Register(string email, string password)
        {
            try
            {
                var auth = await authProvider.CreateUserWithEmailAndPasswordAsync(email, password);
                return auth.FirebaseToken;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // Giriş Yapma Fonksiyonu
        public async Task<string> Login(string email, string password)
        {
            try
            {
                var auth = await authProvider.SignInWithEmailAndPasswordAsync(email, password);
                return auth.FirebaseToken;
            }
            catch (Exception)
            {
                return null;
            }
        }

        #endregion

        #region Database (Yapılacaklar Listesi)

        // 1. Tüm Görevleri Getir
        public async Task<List<TodoItem>> GetAllTodos()
        {
            try
            {
                // Veritabanındaki "Todos" başlığı altındaki her şeyi çek
                var todos = await firebaseClient
                    .Child("Todos")
                    .OnceAsync<TodoItem>();

                // Gelen veriyi bizim TodoItem listemize dönüştür
                return todos.Select(item => new TodoItem
                {
                    Key = item.Key,             // Firebase'in verdiği eşsiz ID (Silme/Güncelleme için şart)
                    Title = item.Object.Title,
                    Detail = item.Object.Detail,
                    Date = item.Object.Date,
                    IsDone = item.Object.IsDone
                }).ToList();
            }
            catch
            {
                // Hata olursa veya veri yoksa boş liste dön
                return new List<TodoItem>();
            }
        }

        // 2. Yeni Görev Ekle
        public async Task AddTodo(string title, string detail, DateTime date)
        {
            try
            {
                await firebaseClient
                    .Child("Todos")
                    .PostAsync(new TodoItem
                    {
                        Title = title,
                        Detail = detail,
                        Date = date,
                        IsDone = false // Yeni görev yapıldı olarak işaretlenmez
                    });
            }
            catch { }
        }

        // 3. Görev Güncelle (Düzenleme veya Yapıldı İşaretleme)
        public async Task UpdateTodo(TodoItem todo)
        {
            try
            {
                // Key (ID) kullanarak ilgili satırı bul ve güncelle
                await firebaseClient
                    .Child("Todos")
                    .Child(todo.Key)
                    .PutAsync(new TodoItem
                    {
                        Title = todo.Title,
                        Detail = todo.Detail,
                        Date = todo.Date,
                        IsDone = todo.IsDone
                    });
            }
            catch { }
        }

        // 4. Görev Sil
        public async Task DeleteTodo(string key)
        {
            try
            {
                // Key (ID) kullanarak sil
                await firebaseClient
                    .Child("Todos")
                    .Child(key)
                    .DeleteAsync();
            }
            catch { }
        }

        #endregion
    }
}