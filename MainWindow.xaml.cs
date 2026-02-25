using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp;

public partial class MainWindow : Window
{
    private LibraryContext _context;

    public MainWindow()
    {
        InitializeComponent();
        _context = new LibraryContext();
        LoadData();
        
        // Подключаем события
        SearchTextBox.TextChanged += SearchTextBox_TextChanged;
        GenreFilterComboBox.SelectionChanged += GenreFilter_Changed;
        ClearFilterButton.Click += ClearFilterButton_Click;
        AddBookButton.Click += AddBookButton_Click;
        EditBookButton.Click += EditBookButton_Click;
        DeleteBookButton.Click += DeleteBookButton_Click;
        ManageAuthorsButton.Click += ManageAuthorsButton_Click;
        ManageGenresButton.Click += ManageGenresButton_Click;
    }

    private void LoadData()
    {
        try
        {
            // Загружаем книги
            BooksDataGrid.ItemsSource = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .ToList();

            // Загружаем жанры для фильтра
            var genres = _context.Genres.ToList();
            genres.Insert(0, new Genre { Id = 0, Name = "Все жанры" });
            GenreFilterComboBox.ItemsSource = genres;
            GenreFilterComboBox.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}");
        }
    }

    private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void GenreFilter_Changed(object sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        try
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            // Фильтр по названию
            if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                query = query.Where(b => b.Title.Contains(SearchTextBox.Text));
            }

            // Фильтр по жанру
            if (GenreFilterComboBox.SelectedItem is Genre selectedGenre && selectedGenre.Id > 0)
            {
                query = query.Where(b => b.GenreId == selectedGenre.Id);
            }

            BooksDataGrid.ItemsSource = query.ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка фильтрации: {ex.Message}");
        }
    }

    private void ClearFilterButton_Click(object sender, RoutedEventArgs e)
    {
        SearchTextBox.Text = "";
        GenreFilterComboBox.SelectedIndex = 0;
    }

    private void AddBookButton_Click(object sender, RoutedEventArgs e)
{
    var bookWindow = new BookWindow(_context);
    if (bookWindow.ShowDialog() == true)
    {
        // Если книга добавлена успешно - обновляем список
        LoadData();
    }
}

private void EditBookButton_Click(object sender, RoutedEventArgs e)
{
    if (BooksDataGrid.SelectedItem is Book selectedBook)
    {
        var bookWindow = new BookWindow(_context, selectedBook);
        if (bookWindow.ShowDialog() == true)
        {
            // Если книга изменена успешно - обновляем список
            LoadData();
        }
    }
    else
    {
        MessageBox.Show("Выберите книгу для редактирования", "Информация", 
            MessageBoxButton.OK, MessageBoxImage.Information);
    }
}

    private void DeleteBookButton_Click(object sender, RoutedEventArgs e)
    {
        if (BooksDataGrid.SelectedItem is Book selectedBook)
        {
            var result = MessageBox.Show($"Удалить '{selectedBook.Title}'?", 
                "Подтверждение", MessageBoxButton.YesNo);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Books.Remove(selectedBook);
                    _context.SaveChanges();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите книгу");
        }
    }

    private void ManageAuthorsButton_Click(object sender, RoutedEventArgs e)
    {
        var authorsWindow = new AuthorsWindow(_context);
        authorsWindow.ShowDialog();
        // После закрытия окна авторов обновляем данные в главном окне
        LoadData();
    }

        private void ManageGenresButton_Click(object sender, RoutedEventArgs e)
    {
        var genresWindow = new GenresWindow(_context);
        genresWindow.ShowDialog();
        // После закрытия окна жанров обновляем данные в главном окне
        LoadData();
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        _context?.Dispose();
    }
}