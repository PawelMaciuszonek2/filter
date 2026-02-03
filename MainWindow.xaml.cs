using System.Windows;
using MovieTracker.ViewModels;
using MovieTracker.Models;

namespace MovieTracker
{
    public partial class MainWindow : Window
    {
        MainViewModel _viewModel = new MainViewModel();

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = _viewModel;
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(MovieInput.Text))
            {
                _viewModel.AllMovies.Add(new Movie { Title = MovieInput.Text });
                MovieInput.Clear();
            }
        }

        private void RemoveBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedMovie = MoviesListBox.SelectedItem as Movie;
            if (selectedMovie != null)
            {
                _viewModel.AllMovies.Remove(selectedMovie);
            }
        }
    }
}