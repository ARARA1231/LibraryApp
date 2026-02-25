using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp;

public partial class GenresWindow : Window
{
    private LibraryContext _context;

    public GenresWindow(LibraryContext context)
    {
        InitializeComponent();
        _context = context;
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            GenresDataGrid.ItemsSource = _context.Genres
                .Include(g => g.Books)
                .OrderBy(g => g.Name)
                .ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddGenreButton_Click(object sender, RoutedEventArgs e)
    {
        var genreWindow = new GenreWindow(_context);
        if (genreWindow.ShowDialog() == true)
        {
            LoadData();
        }
    }

    private void EditGenreButton_Click(object sender, RoutedEventArgs e)
    {
        if (GenresDataGrid.SelectedItem is Genre selectedGenre)
        {
            var genreWindow = new GenreWindow(_context, selectedGenre);
            if (genreWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }
        else
        {
            MessageBox.Show("Выберите жанр для редактирования", "Информация", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void DeleteGenreButton_Click(object sender, RoutedEventArgs e)
    {
        if (GenresDataGrid.SelectedItem is Genre selectedGenre)
        {
            // Проверяем, есть ли у жанра книги
            if (selectedGenre.Books != null && selectedGenre.Books.Any())
            {
                MessageBox.Show($"Нельзя удалить жанр, который используется в книгах. Сначала измените жанр у книг.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить жанр '{selectedGenre.Name}'?", 
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Genres.Remove(selectedGenre);
                    _context.SaveChanges();
                    LoadData();
                    
                    MessageBox.Show("Жанр удалён", "Успех", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        else
        {
            MessageBox.Show("Выберите жанр для удаления", "Информация", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}