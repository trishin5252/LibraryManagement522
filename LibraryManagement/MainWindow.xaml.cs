using System.Windows;
using System.Windows.Data;
using System.Linq;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class MainWindow : Window
    {
        private readonly LibraryContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new LibraryContext();
            LoadData();
        }

        private void LoadData()
        {
            dgBooks.ItemsSource = _context.Books
                .Include(b => b.Authors)
                .Include(b => b.Genres)
                .ToList();

            cmbAuthor.ItemsSource = _context.Authors.ToList();
            cmbAuthor.DisplayMemberPath = "LastName";
            cmbAuthor.SelectedValuePath = "Id";

            cmbGenre.ItemsSource = _context.Genres.ToList();
            cmbGenre.DisplayMemberPath = "Name";
            cmbGenre.SelectedValuePath = "Id";

            txtStatus.Text = $"Загружено книг: {dgBooks.Items.Count}";
        }

        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            var query = _context.Books
                .Include(b => b.Authors)
                .Include(b => b.Genres)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                query = query.Where(b => b.Title.Contains(txtSearch.Text));

            if (cmbAuthor.SelectedValue != null)
            {
                var authorId = (int)cmbAuthor.SelectedValue;
                query = query.Where(b => b.Authors.Any(a => a.Id == authorId));
            }

            if (cmbGenre.SelectedValue != null)
            {
                var genreId = (int)cmbGenre.SelectedValue;
                query = query.Where(b => b.Genres.Any(g => g.Id == genreId));
            }

            dgBooks.ItemsSource = query.ToList();
            txtStatus.Text = $"Найдено книг: {dgBooks.Items.Count}";
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            cmbAuthor.SelectedValue = null;
            cmbGenre.SelectedValue = null;
            LoadData();
        }

        private void btnAddBook_Click(object sender, RoutedEventArgs e)
        {
            var window = new BookWindow(_context, null);
            if (window.ShowDialog() == true)
                LoadData();
        }

        private void btnEditBook_Click(object sender, RoutedEventArgs e)
        {
            if (dgBooks.SelectedItem is Book book)
            {
                var window = new BookWindow(_context, book);
                if (window.ShowDialog() == true)
                    LoadData();
            }
            else
                MessageBox.Show("Выберите книгу для редактирования");
        }

        private void btnDeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (dgBooks.SelectedItem is Book book)
            {
                var result = MessageBox.Show($"Удалить книгу '{book.Title}'?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _context.Books.Remove(book);
                    _context.SaveChanges();
                    LoadData();
                    txtStatus.Text = "Книга удалена";
                }
            }
            else
                MessageBox.Show("Выберите книгу для удаления");
        }

        private void btnAuthors_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorsWindow(_context);
            window.ShowDialog();
            LoadData();
        }

        private void btnGenres_Click(object sender, RoutedEventArgs e)
        {
            var window = new GenresWindow(_context);
            window.ShowDialog();
            LoadData();
        }

        protected override void OnClosed(EventArgs e)
        {
            _context.Dispose();
            base.OnClosed(e);
        }
    }

    public class AuthorsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is System.Collections.Generic.ICollection<Author> authors && authors.Any())
                return string.Join(", ", authors.Select(a => $"{a.LastName} {a.FirstName}"));
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class GenresConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is System.Collections.Generic.ICollection<Genre> genres && genres.Any())
                return string.Join(", ", genres.Select(g => g.Name));
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}