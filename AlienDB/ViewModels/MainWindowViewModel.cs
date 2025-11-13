using System.Collections.ObjectModel;
using AlienDB.Models;
using AlienDB.Data;

namespace AlienDB.ViewModels
{
    public class MainWindowViewModel
    {
        public ObservableCollection<FilmyAlienModel> Movies { get; }
        public ObservableCollection<PostacAlienModel> Characters { get; }

        private readonly FilmyAlienData _filmyAlienData;
        private readonly PostacieAlienData _postacAlienData;

        public MainWindowViewModel()
        {
            _filmyAlienData = new FilmyAlienData();
            Movies = _filmyAlienData.Movies;
            
            _postacAlienData = new PostacieAlienData();
            Characters = _postacAlienData.Characters;
        }
    }
}