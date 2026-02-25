using System;
using System.Windows;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp;

public partial class GenreWindow : Window
{
    private LibraryContext _context;
    private Genre _currentGenre;
    private bool _isEditMode;

    // Конструктор для добавления нового жанра
    public GenreWindow(LibraryContext context) : this()
    {
        _context = context;
        _currentGenre = new Genre();
        _isEditMode = false;
        Title = "Добавление жанра";
    }

    // Конструктор для редактирования существующего жанра
    public GenreWindow(LibraryContext context, Genre genre) : this()
    {
        _context = context;
        _currentGenre = genre;
        _isEditMode = true;
        Title = "Редактирование жанра";
        LoadGenreData();
    }

    private GenreWindow()
    {
        InitializeComponent();
    }

    private void LoadGenreData()
    {
        NameTextBox.Text = _currentGenre.Name;
        DescriptionTextBox.Text = _currentGenre.Description;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название жанра", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Заполняем данные жанра
            _currentGenre.Name = NameTextBox.Text.Trim();
            _currentGenre.Description = DescriptionTextBox.Text.Trim();

            if (_isEditMode)
            {
                _context.Genres.Update(_currentGenre);
            }
            else
            {
                _context.Genres.Add(_currentGenre);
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