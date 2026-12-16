using System.Collections.ObjectModel;
using GameCollection.Models;

namespace GameCollection;

public partial class MainPage : ContentPage
{
    private readonly GameRepository _repository;
    private readonly ObservableCollection<Game> _games = new();
    private Game? _selectedGame;
    private List<Game> _allGames = new();
    private bool _isLoading;

    private static readonly string[] Genres =
    {
        "RPG", "Akcja", "Strategia", "Symulator", "Przygodowa", "Inne"
    };

    public MainPage(GameRepository repository)
    {
        InitializeComponent();
        _repository = repository;
        GenrePicker.ItemsSource = Genres;
        GamesCollection.ItemsSource = _games;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_isLoading)
            return;

        _isLoading = true;
        try
        {
            await _repository.InitializeAsync();
            await RefreshGamesAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Błąd bazy danych",
                $"Nie udało się otworzyć bazy danych: {ex.Message}", "OK");
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async Task RefreshGamesAsync()
    {
        _allGames = await _repository.GetAllAsync();
        ApplySearch(SearchEntry.Text);
    }

    private void ApplySearch(string? searchText)
    {
        string query = (searchText ?? string.Empty).Trim();

        var filtered = string.IsNullOrWhiteSpace(query)
            ? _allGames
            : _allGames.Where(game =>
                game.Title.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        _games.Clear();
        foreach (var game in filtered)
            _games.Add(game);
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        ApplySearch(e.NewTextValue);
    }

    private void OnGameSelected(object sender, SelectionChangedEventArgs e)
    {
        // Pusty wybór (np. po odświeżeniu listy lub wyszukiwaniu) ignorujemy,
        // aby nie utracić edytowanej gry. Wybór zerujemy tylko w ClearForm().
        if (e.CurrentSelection.FirstOrDefault() is not Game selected)
            return;

        _selectedGame = selected;

        TitleEntry.Text = _selectedGame.Title;
        GenrePicker.SelectedItem = _selectedGame.Genre;
        RatingEntry.Text = _selectedGame.Rating.ToString();
        CompletedCheckBox.IsChecked = _selectedGame.IsCompleted;
        StatusLabel.Text = "Edytujesz wybraną grę.";
        StatusLabel.TextColor = Color.FromArgb("#2563EB");
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string title = TitleEntry.Text?.Trim() ?? string.Empty;
        string? genre = GenrePicker.SelectedItem as string;
        string ratingText = RatingEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title))
        {
            await ShowValidationErrorAsync("Wpisz tytuł gry.");
            return;
        }

        if (string.IsNullOrWhiteSpace(genre))
        {
            await ShowValidationErrorAsync("Wybierz gatunek gry.");
            return;
        }

        if (!int.TryParse(ratingText, out int rating))
        {
            await ShowValidationErrorAsync("Ocena musi być liczbą całkowitą.");
            return;
        }

        if (rating < 1 || rating > 10)
        {
            await ShowValidationErrorAsync("Niepoprawna ocena. Podaj wartość od 1 do 10.");
            return;
        }

        bool isEditing = _selectedGame is not null;
        Game game = _selectedGame ?? new Game();

        game.Title = title;
        game.Genre = genre;
        game.Rating = rating;
        game.IsCompleted = CompletedCheckBox.IsChecked;

        try
        {
            await _repository.SaveAsync(game);
            await RefreshGamesAsync();
            ClearForm();
            StatusLabel.Text = isEditing ? "Gra została zaktualizowana." : "Gra została zapisana.";
            StatusLabel.TextColor = Color.FromArgb("#15803D");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Błąd", $"Nie udało się zapisać gry: {ex.Message}", "OK");
        }
    }

    private async Task ShowValidationErrorAsync(string message)
    {
        StatusLabel.Text = message;
        StatusLabel.TextColor = Color.FromArgb("#B91C1C");
        await DisplayAlert("Błędne dane", message, "OK");
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_selectedGame is null)
        {
            await DisplayAlert("Informacja", "Najpierw wybierz grę z listy.", "OK");
            return;
        }

        bool confirmed = await DisplayAlert(
            "Potwierdzenie usunięcia",
            $"Czy na pewno chcesz usunąć grę „{_selectedGame.Title}”?",
            "Tak, usuń",
            "Anuluj");

        if (!confirmed)
            return;

        try
        {
            await _repository.DeleteAsync(_selectedGame);
            await RefreshGamesAsync();
            ClearForm();
            StatusLabel.Text = "Gra została usunięta.";
            StatusLabel.TextColor = Color.FromArgb("#15803D");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Błąd", $"Nie udało się usunąć gry: {ex.Message}", "OK");
        }
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        _selectedGame = null;
        TitleEntry.Text = string.Empty;
        GenrePicker.SelectedItem = null;
        RatingEntry.Text = string.Empty;
        CompletedCheckBox.IsChecked = false;
        GamesCollection.SelectedItem = null;
        StatusLabel.Text = "Formularz wyczyszczony.";
        StatusLabel.TextColor = Color.FromArgb("#475569");
    }
}
