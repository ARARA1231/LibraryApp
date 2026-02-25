using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp;

public partial class AuthorsWindow : Window
{
    private LibraryContext _context;

    public AuthorsWindow(LibraryContext context)
    {
        InitializeComponent();
        _context = context;
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            AuthorsDataGrid.ItemsSource = _context.Authors
                .Include(a => a.Books)
                .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
                .ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddAuthorButton_Click(object sender, RoutedEventArgs e)
    {
        var authorWindow = new AuthorWindow(_context);
        if (authorWindow.ShowDialog() == true)
        {
            LoadData();
        }
    }

    private void EditAuthorButton_Click(object sender, RoutedEventArgs e)
    {
        if (AuthorsDataGrid.SelectedItem is Author selectedAuthor)
        {
            var authorWindow = new AuthorWindow(_context, selectedAuthor);
            if (authorWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }
        else
        {
            MessageBox.Show("Выберите автора для редактирования", "Информация", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void DeleteAuthorButton_Click(object sender, RoutedEventArgs e)
    {
        if (AuthorsDataGrid.SelectedItem is Author selectedAuthor)
        {
            // Проверяем, есть ли у автора книги
            if (selectedAuthor.Books != null && selectedAuthor.Books.Any())
            {
                MessageBox.Show($"Нельзя удалить автора, у которого есть книги. Сначала удалите все книги автора.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить автора {selectedAuthor.FirstName} {selectedAuthor.LastName}?", 
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Authors.Remove(selectedAuthor);
                    _context.SaveChanges();
                    LoadData();
                    
                    MessageBox.Show("Автор удалён", "Успех", 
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
            MessageBox.Show("Выберите автора для удаления", "Информация", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}