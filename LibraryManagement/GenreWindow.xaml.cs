using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class GenreWindow : Window
    {
        private readonly LibraryContext _context;
        private readonly Genre _genre;

        public GenreWindow(LibraryContext context, Genre genre)
        {
            InitializeComponent();
            _context = context;
            _genre = genre;

            if (_genre != null)
            {
                Title = "Редактирование жанра";
                txtName.Text = _genre.Name;
                txtDescription.Text = _genre.Description;
            }
            else
            {
                Title = "Добавление жанра";
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название жанра");
                return;
            }

            int genreId = _genre != null ? _genre.Id : 0;

            var existingGenre = _context.Genres
                .FirstOrDefault(g => g.Name == txtName.Text &&
                                    g.Id != genreId);

            if (existingGenre != null)
            {
                MessageBox.Show($"Жанр '{txtName.Text}' уже существует!");
                return;
            }

            if (_genre == null)
            {
                var newGenre = new Genre
                {
                    Name = txtName.Text,
                    Description = txtDescription.Text
                };
                _context.Genres.Add(newGenre);
            }
            else
            {
                _genre.Name = txtName.Text;
                _genre.Description = txtDescription.Text;
            }

            _context.SaveChanges();
            DialogResult = true;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}