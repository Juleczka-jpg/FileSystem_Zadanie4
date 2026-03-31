namespace MauiApp24
{
    public partial class MainPage : ContentPage
    {
        string sciezkaEksportu => Path.Combine(FileSystem.Current.AppDataDirectory, "notatki_eksport.txt");

        public MainPage()
        {
            InitializeComponent();
        }

        /**********************************************************
        nazwa funkcji: OnExportClicked
        opis: Pobiera treść z Editora, dodaje linię z datą eksportu i zapisuje całość do pliku notatki_eksport.txt.
        parametry: sender - obiekt wywołujący zdarzenie(przycisk), e - argument zdarzenia kliknięcia
        zwracany typ i opis: async void - nie zwraca wartości.
        autor: Julia Nowakowska
        ***********************************************************/
        async void OnExportClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NotesEditor.Text))
            {
                await DisplayAlert("Błąd", "Nie ma nic do wyeksportowania!", "OK");
                return;
            }

            try
            {
                string naglowek = $"--- Eksport z dnia: {DateTime.Now:dd.MM.yyyy HH:mm} ---\n";
                string tresc = naglowek + NotesEditor.Text;

                await File.WriteAllTextAsync(sciezkaEksportu, tresc);

                StatusLabel.Text = $"Ostatni eksport: {DateTime.Now:HH:mm:ss}";
                StatusLabel.TextColor = Colors.DarkGreen;

                await DisplayAlert("Sukces", $"Wyeksportowano do:\n{sciezkaEksportu}", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd zapisu", ex.Message, "OK");
            }
        }

        /**********************************************************
        nazwa funkcji: OnImportClicked
        opis: Pozwala użytkownikowi wybrać plik .txt za pomocą FilePicker. 
              Odczytuje go i wpisuje zawartość do Editora.
        parametry: sender - obiekt wywołujący zdarzenie(przycisk), e - argument zdarzenia kliknięcia
        zwracany typ i opis: async void - nie zwraca wartości.
        autor: Julia Nowakowska
        ***********************************************************/
        async void OnImportClicked(object sender, EventArgs e)
        {
            try
            {
                var opcje = new PickOptions
                {
                    PickerTitle = "Wybierz plik notatek (.txt)",
                    FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                    {
                        { DevicePlatform.Android, new[] { "text/plain" } },
                        { DevicePlatform.iOS, new[] { "public.plain-text" } },
                        { DevicePlatform.WinUI, new[] { ".txt" } },
                    })
                };

                var wynik = await FilePicker.Default.PickAsync(opcje);

                if (wynik == null)
                {
                    StatusLabel.Text = "Import anulowany";
                    StatusLabel.TextColor = Colors.Gray;
                    return;
                }

                using var strumien = await wynik.OpenReadAsync();
                using var czytnik = new StreamReader(strumien);
                string tresc = await czytnik.ReadToEndAsync();

                NotesEditor.Text = tresc;

                StatusLabel.Text = $"Ostatni import: {wynik.FileName} ({DateTime.Now:HH:mm:ss})";
                StatusLabel.TextColor = Colors.Blue;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd importu", $"Nieprawidłowy plik: {ex.Message}", "OK");
                StatusLabel.Text = "Błąd podczas importu";
                StatusLabel.TextColor = Colors.Red;
            }
        }
    }
}