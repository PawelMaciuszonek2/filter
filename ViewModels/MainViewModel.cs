using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using MovieTracker.Models;

namespace MovieTracker.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        // Lista wszystkich filmów
        public ObservableCollection<Movie> AllMovies { get; set; }

        // Widok listy, który pozwala na filtrowanie bez usuwania danych
        public ICollectionView MoviesView { get; set; }

        private string _filterText;
        public string FilterText
        {
            get => _filterText;
            set
            {
                _filterText = value;
                OnPropertyChanged(nameof(FilterText));
                MoviesView.Refresh(); // Odświeża widok przy każdej zmianie tekstu
            }
        }

        public MainViewModel()
        {
            AllMovies = new ObservableCollection<Movie>();
            MoviesView = CollectionViewSource.GetDefaultView(AllMovies);

            // Logika filtrowania
            MoviesView.Filter = item =>
            {
                if (string.IsNullOrEmpty(FilterText)) return true;
                var movie = item as Movie;
                return movie.Title.Contains(FilterText, System.StringComparison.OrdinalIgnoreCase);
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}