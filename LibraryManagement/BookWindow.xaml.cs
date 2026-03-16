using System.Windows;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class BookWindow : Window
    {
        private readonly LibraryContext _context;
        private readonly Book? _book;

        public BookWindow(LibraryContext context, Book book)
        {
            InitializeComponent();
            _context = context;
            _book = book;

            lstAuthors.ItemsSource = _context.Authors.ToList();
            lstGenres.ItemsSource = _context.Genres.ToList();

            if (_book != null)
            {
                Title = "Редактирование книги";
                txtTitle.Text = _book.Title;
                txtYear.Text = _book.PublishYear.ToString();
                txtISBN.Text = _book.ISBN;
                txtQuantity.Text = _book.QuantityInStock.ToString();

                foreach (var author in _book.Authors)
                    lstAuthors.SelectedItems.Add(author);

                foreach (var genre in _book.Genres)
                    lstGenres.SelectedItems.Add(genre);
            }
            else
            {
                Title = "Добавление книги";
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги");
                return;
            }

            if (lstAuthors.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одного автора");
                return;
            }

            if (lstGenres.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы один жанр");
                return;
            }

            if (!int.TryParse(txtYear.Text, out int year) || !int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Некорректные числовые значения");
                return;
            }

            int bookId = _book != null ? _book.Id : 0;

            // Проверка на дубликат по ISBN
            if (!string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                var existingBookByISBN = _context.Books
                    .FirstOrDefault(b => b.ISBN == txtISBN.Text && b.Id != bookId);

                if (existingBookByISBN != null)
                {
                    MessageBox.Show($"Книга с ISBN '{txtISBN.Text}' уже существует!");
                    return;
                }
            }

            // Проверка на дубликат по названию, году и авторам
            var existingBookByTitle = _context.Books
                .Include(b => b.Authors)
                .FirstOrDefault(b => b.Title == txtTitle.Text &&
                                    b.PublishYear == year &&
                                    b.Id != bookId);

            if (existingBookByTitle != null)
            {
                var existingAuthorIds = existingBookByTitle.Authors.Select(a => a.Id).OrderBy(id => id);
                var newAuthorIds = lstAuthors.SelectedItems.Cast<Author>().Select(a => a.Id).OrderBy(id => id);

                if (existingAuthorIds.SequenceEqual(newAuthorIds))
                {
                    MessageBox.Show($"Книга '{txtTitle.Text}' ({year}) с такими же авторами уже существует!");
                    return;
                }
            }

            if (_book == null)
            {
                var newBook = new Book
                {
                    Title = txtTitle.Text,
                    PublishYear = year,
                    ISBN = txtISBN.Text,
                    QuantityInStock = quantity
                };

                foreach (Author author in lstAuthors.SelectedItems)
                    newBook.Authors.Add(author);

                foreach (Genre genre in lstGenres.SelectedItems)
                    newBook.Genres.Add(genre);

                _context.Books.Add(newBook);
            }
            else
            {
                _book.Title = txtTitle.Text;
                _book.PublishYear = year;
                _book.ISBN = txtISBN.Text;
                _book.QuantityInStock = quantity;

                _context.Entry(_book).Collection(b => b.Authors).Load();
                _context.Entry(_book).Collection(b => b.Genres).Load();

                _book.Authors.Clear();
                _book.Genres.Clear();

                foreach (Author author in lstAuthors.SelectedItems)
                    _book.Authors.Add(author);

                foreach (Genre genre in lstGenres.SelectedItems)
                    _book.Genres.Add(genre);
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