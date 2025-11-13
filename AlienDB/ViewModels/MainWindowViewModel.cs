using System.Collections.ObjectModel;
using AlienDB.Models;
using AlienDB.ViewModels;

namespace AlienDB.ViewModels
{
    public class MainWindowViewModel
    {
        public ObservableCollection<FilmyAlienModel> Movies { get; }

        private readonly FilmyAlienViewModel _filmyAlienData;

        public MainWindowViewModel()
        {
            _filmyAlienData = new FilmyAlienViewModel();
            Movies = _filmyAlienData.Movies;
        }
    }
}