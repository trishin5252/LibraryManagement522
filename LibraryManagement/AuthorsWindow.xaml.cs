using System.Windows;
using System.Linq;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class AuthorsWindow : Window
    {
        private readonly LibraryContext _context;

        public AuthorsWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadData();
        }

        private void LoadData()
        {
            dgAuthors.ItemsSource = _context.Authors.ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorWindow(_context, null);
            if (window.ShowDialog() == true)
                LoadData();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgAuthors.SelectedItem is Author author)
            {
                var window = new AuthorWindow(_context, author);
                if (window.ShowDialog() == true)
                    LoadData();
            }
            else
                MessageBox.Show("Выберите автора для редактирования");
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgAuthors.SelectedItem is Author author)
            {
                var result = MessageBox.Show($"Удалить автора '{author.FirstName} {author.LastName}'?", "Подтверждение", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _context.Authors.Remove(author);
                    _context.SaveChanges();
                    LoadData();
                }
            }
            else
                MessageBox.Show("Выберите автора для удаления");
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}