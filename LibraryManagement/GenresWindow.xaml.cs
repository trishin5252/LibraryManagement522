using System.Windows;
using System.Linq;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class GenresWindow : Window
    {
        private readonly LibraryContext _context;

        public GenresWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadData();
        }

        private void LoadData()
        {
            dgGenres.ItemsSource = _context.Genres.ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var window = new GenreWindow(_context, null);
            if (window.ShowDialog() == true)
                LoadData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgGenres.SelectedItem is Genre genre)
            {
                var window = new GenreWindow(_context, genre);
                if (window.ShowDialog() == true)
                    LoadData();
            }
            else
                MessageBox.Show("Выберите жанр для редактирования");
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgGenres.SelectedItem is Genre genre)
            {
                var result = MessageBox.Show($"Удалить жанр '{genre.Name}'?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _context.Genres.Remove(genre);
                    _context.SaveChanges();
                    LoadData();
                }
            }
            else
                MessageBox.Show("Выберите жанр для удаления");
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}