using System.Collections.ObjectModel;
using AlienDB.Models;

namespace AlienDB.ViewModels;


public class FilmyAlienViewModel
{
    public ObservableCollection<FilmyAlienModel> Movies { get; set; }

    public FilmyAlienViewModel()
    {
        Movies = new ObservableCollection<FilmyAlienModel>
        {
            new FilmyAlienModel
            {
                OriginalTitle = "Alien",
                PolishTitle = "Obcy – ósmy pasażer Nostromo",
                ReleaseYear = 1979,
                Director = "Ridley Scott",
                Screenwriter = "Dan O’Bannon",
                Genre = "Sci-Fi / Horror",
                DurationMinutes = 117,
                IMDbRating = 8.5,
                MainCharacters = "Ellen Ripley, Dallas, Ash, Lambert, Kane",
                Ship = "USCSS Nostromo",
                PlotDescription = "Załoga statku handlowego Nostromo odbiera sygnał z nieznanej planety. Po lądowaniu odkrywają obcą formę życia, która zaczyna eliminować członków załogi jeden po drugim.",
                FunFact = "Scena z „wyskakującym potworem” z klatki piersiowej aktora była niespodzianką dla obsady – ich reakcje są autentyczne."
            },
            new FilmyAlienModel
            {
                OriginalTitle = "Aliens",
                PolishTitle = "Obcy – decydujące starcie",
                ReleaseYear = 1986,
                Director = "James Cameron",
                Screenwriter = "James Cameron, David Giler, Walter Hill",
                Genre = "Sci-Fi / Akcja / Horror",
                DurationMinutes = 137,
                IMDbRating = 8.4,
                MainCharacters = "Ellen Ripley, Hicks, Newt, Bishop, Vasquez",
                Ship = "USS Sulaco",
                PlotDescription = "Ripley, jedyna ocalała z wcześniejszego ataku obcego, wraca z oddziałem kolonialnych marines na księżyc LV-426, by zbadać utratę kontaktu z kolonią. Wkrótce stają oko w oko z armią obcych.",
                FunFact = "James Cameron napisał scenariusz podczas lotu do Londynu, tworząc tytuł, który jest liczbą mnogą słowa „Alien” – symbolicznie zapowiadając, że tym razem potworów będzie więcej."
            },
            new FilmyAlienModel
            {
                OriginalTitle = "Alien³",
                PolishTitle = "Obcy³",
                ReleaseYear = 1992,
                Director = "David Fincher",
                Screenwriter = "David Giler, Walter Hill, Larry Ferguson",
                Genre = "Sci-Fi / Horror",
                DurationMinutes = 114,
                IMDbRating = 6.5,
                MainCharacters = "Ellen Ripley, Dillon, Clemens, Morse, Andrews",
                Ship = "E.E.V. z USS Sulaco (katastrofa)",
                PlotDescription = "Po katastrofie statku Sulaco Ripley trafia na więzienną planetę Fiorina 161, gdzie wkrótce pojawia się obcy. Pozbawiona broni i wsparcia, musi walczyć o życie wśród skazańców i odkrywa, że nosi w sobie embrion królowej obcych.",
                FunFact = "David Fincher zadebiutował tym filmem jako reżyser, jednak miał ograniczoną kontrolę twórczą – produkcja była pełna konfliktów."
            },
            new FilmyAlienModel
            {
                OriginalTitle = "Alien: Resurrection",
                PolishTitle = "Obcy: Przebudzenie",
                ReleaseYear = 1997,
                Director = "Jean-Pierre Jeunet",
                Screenwriter = "Joss Whedon",
                Genre = "Sci-Fi / Horror",
                DurationMinutes = 109,
                IMDbRating = 6.2,
                MainCharacters = "Ellen Ripley (klon), Call, Johner, Christie, Dr. Gediman",
                Ship = "USM Auriga",
                PlotDescription = "Dwieście lat po śmierci Ripley naukowcy klonują ją, by wydobyć królową obcych z jej ciała. Klonowana Ripley zyskuje niezwykłe zdolności i wraz z grupą kosmicznych najemników musi zapobiec katastrofie, gdy obcy wydostają się na wolność.",
                FunFact = "Postać androidki Call gra Winona Ryder, a film miał być początkiem nowej trylogii, która jednak nigdy nie powstała."
            },
            new FilmyAlienModel
            {
                OriginalTitle = "Prometheus",
                PolishTitle = "Prometeusz",
                ReleaseYear = 2012,
                Director = "Ridley Scott",
                Screenwriter = "Jon Spaihts, Damon Lindelof",
                Genre = "Sci-Fi / Thriller",
                DurationMinutes = 124,
                IMDbRating = 7.0,
                MainCharacters = "Elizabeth Shaw, David, Charlie Holloway, Meredith Vickers",
                Ship = "USCSS Prometheus",
                PlotDescription = "Ekspedycja naukowa wyrusza na odległą planetę, by odkryć pochodzenie ludzkości. Na miejscu załoga Prometeusza odkrywa ruiny cywilizacji Inżynierów oraz coś, co nigdy nie powinno zostać obudzone.",
                FunFact = "Ridley Scott planował, aby film stanowił zarówno prequel „Obcego”, jak i samodzielną opowieść o powstaniu życia i człowieka."
            },
            new FilmyAlienModel
            {
                OriginalTitle = "Alien: Covenant",
                PolishTitle = "Obcy: Przymierze",
                ReleaseYear = 2017,
                Director = "Ridley Scott",
                Screenwriter = "John Logan, Dante Harper",
                Genre = "Sci-Fi / Horror",
                DurationMinutes = 122,
                IMDbRating = 6.4,
                MainCharacters = "Daniels, David, Walter, Oram, Tennessee",
                Ship = "USCSS Covenant",
                PlotDescription = "Załoga statku kolonizacyjnego Covenant odkrywa nieznaną planetę, idealną do osiedlenia. Na miejscu natrafiają jednak na Davida – syntetyka ocalałego z Prometeusza – oraz nowe formy obcych stworzeń.",
                FunFact = "Film pierwotnie miał być zatytułowany „Paradise Lost”, a reżyser planował jeszcze jedną część łączącą fabułę z oryginalnym „Obcym”."
            }
        };
    }
}

