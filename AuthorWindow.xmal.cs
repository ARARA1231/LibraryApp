using System;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp;

public partial class AuthorWindow : Window
{
    private LibraryContext _context;
    private Author _currentAuthor;
    private bool _isEditMode;

    // Конструктор для добавления нового автора
    public AuthorWindow(LibraryContext context) : this()
    {
        _context = context;
        _currentAuthor = new Author();
        _isEditMode = false;
        Title = "Добавление автора";
        BirthDatePicker.SelectedDate = DateTime.Today.AddYears(-30); // По умолчанию 30 лет назад
    }

    // Конструктор для редактирования существующего автора
    public AuthorWindow(LibraryContext context, Author author) : this()
    {
        _context = context;
        _currentAuthor = author;
        _isEditMode = true;
        Title = "Редактирование автора";
        LoadAuthorData();
    }

    private AuthorWindow()
    {
        InitializeComponent();
    }

    private void LoadAuthorData()
    {
        FirstNameTextBox.Text = _currentAuthor.FirstName;
        LastNameTextBox.Text = _currentAuthor.LastName;
        BirthDatePicker.SelectedDate = _currentAuthor.BirthDate;
        CountryTextBox.Text = _currentAuthor.Country;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                MessageBox.Show("Введите имя автора", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                MessageBox.Show("Введите фамилию автора", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (BirthDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату рождения", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Заполняем данные автора
            _currentAuthor.FirstName = FirstNameTextBox.Text.Trim();
            _currentAuthor.LastName = LastNameTextBox.Text.Trim();
            _currentAuthor.BirthDate = BirthDatePicker.SelectedDate.Value;
            _currentAuthor.Country = CountryTextBox.Text.Trim();

            if (_isEditMode)
            {
                _context.Authors.Update(_currentAuthor);
            }
            else
            {
                _context.Authors.Add(_currentAuthor);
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