using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class AuthorWindow : Window
    {
        private readonly LibraryContext _context;
        private readonly Author _author;

        public AuthorWindow(LibraryContext context, Author author)
        {
            InitializeComponent();
            _context = context;
            _author = author;

            if (_author != null)
            {
                Title = "Редактирование автора";
                txtFirstName.Text = _author.FirstName;
                txtLastName.Text = _author.LastName;
                dpBirthDate.SelectedDate = _author.BirthDate;
                txtCountry.Text = _author.Country;
            }
            else
            {
                Title = "Добавление автора";
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите имя и фамилию");
                return;
            }

            int authorId = _author != null ? _author.Id : 0;

            var existingAuthor = _context.Authors
                .FirstOrDefault(a => a.FirstName == txtFirstName.Text &&
                                    a.LastName == txtLastName.Text &&
                                    a.Id != authorId);

            if (existingAuthor != null)
            {
                MessageBox.Show($"Автор '{txtFirstName.Text} {txtLastName.Text}' уже существует!");
                return;
            }

            if (_author == null)
            {
                var newAuthor = new Author
                {
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    BirthDate = dpBirthDate.SelectedDate ?? DateTime.Today,
                    Country = txtCountry.Text
                };
                _context.Authors.Add(newAuthor);
            }
            else
            {
                _author.FirstName = txtFirstName.Text;
                _author.LastName = txtLastName.Text;
                _author.BirthDate = dpBirthDate.SelectedDate ?? _author.BirthDate;
                _author.Country = txtCountry.Text;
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