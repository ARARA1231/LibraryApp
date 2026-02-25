using System;
using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        using (var db = new LibraryContext())
        {
            // Создаём БД, если её нет
            db.Database.EnsureCreated();
            
            // Проверяем, есть ли уже данные
            if (!db.Authors.Any())
            {
                // Создаём автора
                var author = new Author
                {
                    FirstName = "Лев",
                    LastName = "Толстой",
                    BirthDate = new DateTime(1828, 9, 9),
                    Country = "Россия"
                };
                
                // Создаём жанр
                var genre = new Genre
                {
                    Name = "Роман",
                    Description = "Художественное произведение"
                };
                
                // Добавляем в БД
                db.Authors.Add(author);
                db.Genres.Add(genre);
                db.SaveChanges();
                
                // Создаём книгу
                var book = new Book
                {
                    Title = "Война и мир",
                    PublishYear = 1869,
                    ISBN = "978-5-17-082650-6",
                    QuantityInStock = 10,
                    AuthorId = author.Id,
                    GenreId = genre.Id
                };
                
                db.Books.Add(book);
                db.SaveChanges();
                
                Console.WriteLine("Тестовые данные добавлены!");
            }
        }
    }
}