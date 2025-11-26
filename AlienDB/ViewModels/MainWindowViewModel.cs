using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using AlienDB.Data;
using AlienDB.Models;
using Avalonia.Threading;

namespace AlienDB.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private readonly FilmyAlienData _filmData = new();
        private readonly PostacieAlienData _postacData = new();

        public ObservableCollection<FilmyAlienModel> Movies { get; }
        public ObservableCollection<PostacAlienModel> Characters { get; }
        public ObservableCollection<PostacAlienModel> FilteredCharacters { get; } = new();
        public ObservableCollection<string> Races { get; } = new();

        private string _newMovieTitlePolish;
        public string NewMovieTitlePolish { get => _newMovieTitlePolish; set { if (_newMovieTitlePolish != value) { _newMovieTitlePolish = value; OnPropertyChanged(nameof(NewMovieTitlePolish)); } } }
        private string _newMovieTitleOriginal;
        public string NewMovieTitleOriginal { get => _newMovieTitleOriginal; set { if (_newMovieTitleOriginal != value) { _newMovieTitleOriginal = value; OnPropertyChanged(nameof(NewMovieTitleOriginal)); } } }
        private int _newMovieYear = DateTime.Now.Year;
        public int NewMovieYear { get => _newMovieYear; set { if (_newMovieYear != value) { _newMovieYear = value; OnPropertyChanged(nameof(NewMovieYear)); } } }
        private string _newMovieDirector;
        public string NewMovieDirector { get => _newMovieDirector; set { if (_newMovieDirector != value) { _newMovieDirector = value; OnPropertyChanged(nameof(NewMovieDirector)); } } }
        private string _newMovieGenre;
        public string NewMovieGenre { get => _newMovieGenre; set { if (_newMovieGenre != value) { _newMovieGenre = value; OnPropertyChanged(nameof(NewMovieGenre)); } } }
        private int _newMovieDuration;
        public int NewMovieDuration { get => _newMovieDuration; set { if (_newMovieDuration != value) { _newMovieDuration = value; OnPropertyChanged(nameof(NewMovieDuration)); } } }
        private double _newMovieRating;
        public double NewMovieRating { get => _newMovieRating; set { if (_newMovieRating != value) { _newMovieRating = value; OnPropertyChanged(nameof(NewMovieRating)); } } }
        private string _newMovieScreenwriter;
        public string NewMovieScreenwriter { get => _newMovieScreenwriter; set { if (_newMovieScreenwriter != value) { _newMovieScreenwriter = value; OnPropertyChanged(nameof(NewMovieScreenwriter)); } } }
        private string _newMoviePlot;
        public string NewMoviePlot { get => _newMoviePlot; set { if (_newMoviePlot != value) { _newMoviePlot = value; OnPropertyChanged(nameof(NewMoviePlot)); } } }
        private string _newMovieCharactersInput;
        public string NewMovieCharactersInput { get => _newMovieCharactersInput; set { if (_newMovieCharactersInput != value) { _newMovieCharactersInput = value; OnPropertyChanged(nameof(NewMovieCharactersInput)); } } }
        private string _newMovieShip;
        public string NewMovieShip { get => _newMovieShip; set { if (_newMovieShip != value) { _newMovieShip = value; OnPropertyChanged(nameof(NewMovieShip)); } } }
        private string _newMovieFunFact;
        public string NewMovieFunFact { get => _newMovieFunFact; set { if (_newMovieFunFact != value) { _newMovieFunFact = value; OnPropertyChanged(nameof(NewMovieFunFact)); } } }


        private FilmyAlienModel _selectedMovie;
        public FilmyAlienModel SelectedMovie
        {
            get => _selectedMovie;
            set
            {
                if (_selectedMovie != value)
                {
                    _selectedMovie = value;
                    OnPropertyChanged(nameof(SelectedMovie));
                    ((RelayCommand)RemoveMovieCommand).RaiseCanExecuteChanged();
                }
            }
        }

        private string _selectedRace = "Wszystkie";
        public string SelectedRace
        {
            get => _selectedRace;
            set
            {
                if (_selectedRace != value)
                {
                    _selectedRace = value;
                    OnPropertyChanged(nameof(SelectedRace));
                    UpdateFilteredCharacters();
                }
            }
        }

        public ICommand AddMovieCommand { get; }
        public ICommand RemoveMovieCommand { get; }

        public MainWindowViewModel()
        {
            Movies = _filmData.Movies;
            Characters = _postacData.Characters;

            UpdateFilteredCharacters();
            InitializeRacesList();

            AddMovieCommand = new RelayCommand(_ => AddMovie());
            RemoveMovieCommand = new RelayCommand(_ => RemoveMovie(), _ => SelectedMovie != null);
        }

        private void AddMovie()
        {
            if (string.IsNullOrWhiteSpace(NewMovieTitlePolish))
                return;

            var movie = new FilmyAlienModel
            {
                PolishTitle = NewMovieTitlePolish,
                OriginalTitle = NewMovieTitleOriginal,
                ReleaseYear = NewMovieYear,
                Director = NewMovieDirector,
                Genre = NewMovieGenre,
                DurationMinutes = NewMovieDuration,
                IMDbRating = NewMovieRating,
                Screenwriter = NewMovieScreenwriter,
                PlotDescription = NewMoviePlot,
                MainCharacters = NewMovieCharactersInput,
                Ship = NewMovieShip,
                FunFact = NewMovieFunFact
            };

            Movies.Add(movie);

            NewMovieTitlePolish = "";
            NewMovieTitleOriginal = "";
            NewMovieDirector = "";
            NewMovieGenre = "";
            NewMovieDuration = 0;
            NewMovieRating = 0;
            NewMovieScreenwriter = "";
            NewMoviePlot = "";
            NewMovieCharactersInput = "";
            NewMovieShip = "";
            NewMovieFunFact = "";
            NewMovieYear = DateTime.Now.Year;
        }

        private void RemoveMovie()
        {
            if (SelectedMovie != null)
                Movies.Remove(SelectedMovie);
        }

        private void UpdateFilteredCharacters()
        {
            FilteredCharacters.Clear();

            var characters = Characters.AsEnumerable();

            if (SelectedRace != "Wszystkie")
                characters = characters.Where(c => c.Gatunek == SelectedRace);

            foreach (var c in characters)
                FilteredCharacters.Add(c);
        }

        private void InitializeRacesList()
        {
            Races.Clear();

            var races = Characters
                .Select(c => c.Gatunek)
                .Distinct()
                .ToList();

            Races.Add("Wszystkie");

            foreach (var r in races)
                Races.Add(r);

            if (!Races.Contains(SelectedRace))
                SelectedRace = "Wszystkie";
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string prop) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter) =>
            _canExecute == null || _canExecute(parameter);

        public void Execute(object parameter) =>
            _execute(parameter);

        public void RaiseCanExecuteChanged() =>
            Dispatcher.UIThread.Post(() => CanExecuteChanged?.Invoke(this, EventArgs.Empty));
    }
}

