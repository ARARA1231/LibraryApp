using System;
using System.Linq;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp;

public partial class BookWindow : Window
{
    private LibraryContext _context;
    private Book _currentBook;
    private bool _isEditMode;

    // Конструктор для добавления новой книги
    public BookWindow(LibraryContext context) : this()
    {
        _context = context;
        _currentBook = new Book();
        _isEditMode = false;
        Title = "Добавление книги";
        LoadComboBoxes();
    }

    // Конструктор для редактирования существующей книги
    public BookWindow(LibraryContext context, Book book) : this()
    {
        _context = context;
        _currentBook = book;
        _isEditMode = true;
        Title = "Редактирование книги";
        LoadComboBoxes();
        LoadBookData();
    }

    private BookWindow()
    {
        InitializeComponent();
    }

    private void LoadComboBoxes()
    {
        // Загружаем авторов
        AuthorComboBox.ItemsSource = _context.Authors
            .ToList()
            .Select(a => new 
            { 
                a.Id, 
                FullName = $"{a.LastName} {a.FirstName}" 
            })
            .ToList();

        // Загружаем жанры
        GenreComboBox.ItemsSource = _context.Genres.ToList();
    }

    private void LoadBookData()
    {
        TitleTextBox.Text = _currentBook.Title;
        YearTextBox.Text = _currentBook.PublishYear.ToString();
        ISBNTextBox.Text = _currentBook.ISBN;
        QuantityTextBox.Text = _currentBook.QuantityInStock.ToString();

        // Выбираем автора в комбобоксе
        if (_currentBook.AuthorId > 0)
        {
            AuthorComboBox.SelectedValue = _currentBook.AuthorId;
        }

        // Выбираем жанр в комбобоксе
        if (_currentBook.GenreId > 0)
        {
            GenreComboBox.SelectedValue = _currentBook.GenreId;
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Проверяем заполнение обязательных полей
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название книги", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (AuthorComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите автора", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (GenreComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите жанр", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(YearTextBox.Text, out int year) || year < 1000 || year > DateTime.Now.Year)
            {
                MessageBox.Show($"Введите корректный год (1000-{DateTime.Now.Year})", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество (0 или больше)", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Заполняем данные книги
            _currentBook.Title = TitleTextBox.Text.Trim();
            _currentBook.PublishYear = year;
            _currentBook.ISBN = ISBNTextBox.Text.Trim();
            _currentBook.QuantityInStock = quantity;
            _currentBook.AuthorId = (int)AuthorComboBox.SelectedValue;
            _currentBook.GenreId = (int)GenreComboBox.SelectedValue;

            if (_isEditMode)
            {
                // Для редактирования - обновляем существующую книгу
                _context.Books.Update(_currentBook);
            }
            else
            {
                // Для добавления - создаём новую
                _context.Books.Add(_currentBook);
            }

            _context.SaveChanges();
            
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}