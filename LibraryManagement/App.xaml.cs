using System.Windows;
using System.Linq;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            InitializeTestData();
        }

        private void InitializeTestData()
        {
            using var context = new LibraryContext();

            if (!context.Authors.Any())
            {
                context.Authors.AddRange(
                    new Author { FirstName = "Лев", LastName = "Толстой", BirthDate = new DateTime(1828, 9, 9), Country = "Россия" },
                    new Author { FirstName = "Фёдор", LastName = "Достоевский", BirthDate = new DateTime(1821, 11, 11), Country = "Россия" },
                    new Author { FirstName = "Александр", LastName = "Пушкин", BirthDate = new DateTime(1799, 6, 6), Country = "Россия" },
                    new Author { FirstName = "Николай", LastName = "Гоголь", BirthDate = new DateTime(1809, 4, 1), Country = "Россия" }
                );
                context.SaveChanges();
            }

            if (!context.Genres.Any())
            {
                context.Genres.AddRange(
                    new Genre { Name = "Роман", Description = "Крупное эпическое произведение" },
                    new Genre { Name = "Поэзия", Description = "Стихотворные произведения" },
                    new Genre { Name = "Драма", Description = "Драматическое произведение" },
                    new Genre { Name = "Фантастика", Description = "Научная фантастика" }
                );
                context.SaveChanges();
            }

            if (!context.Books.Any())
            {
                var authors = context.Authors.ToList();
                var genres = context.Genres.ToList();

                var tolstoy = authors.First(a => a.LastName == "Толстой");
                var dostoevsky = authors.First(a => a.LastName == "Достоевский");
                var pushkin = authors.First(a => a.LastName == "Пушкин");
                var gogol = authors.First(a => a.LastName == "Гоголь");

                var roman = genres.First(g => g.Name == "Роман");
                var poetry = genres.First(g => g.Name == "Поэзия");
                var drama = genres.First(g => g.Name == "Драма");
                var fantasy = genres.First(g => g.Name == "Фантастика");

                var book1 = new Book { Title = "Война и мир", PublishYear = 1869, ISBN = "978-5-17-000001-0", QuantityInStock = 10 };
                book1.Authors.Add(tolstoy);
                book1.Genres.Add(roman);

                var book2 = new Book { Title = "Анна Каренина", PublishYear = 1877, ISBN = "978-5-17-000002-0", QuantityInStock = 15 };
                book2.Authors.Add(tolstoy);
                book2.Genres.Add(roman);

                var book3 = new Book { Title = "Преступление и наказание", PublishYear = 1866, ISBN = "978-5-17-000003-0", QuantityInStock = 12 };
                book3.Authors.Add(dostoevsky);
                book3.Genres.Add(roman);

                var book4 = new Book { Title = "Евгений Онегин", PublishYear = 1833, ISBN = "978-5-17-000004-0", QuantityInStock = 20 };
                book4.Authors.Add(pushkin);
                book4.Genres.Add(poetry);

                var book5 = new Book { Title = "Мёртвые души", PublishYear = 1842, ISBN = "978-5-17-000005-0", QuantityInStock = 7 };
                book5.Authors.Add(gogol);
                book5.Genres.Add(roman);
                book5.Genres.Add(drama);

                context.Books.AddRange(book1, book2, book3, book4, book5);
                context.SaveChanges();
            }
        }
    }
}