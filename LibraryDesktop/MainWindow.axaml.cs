using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using LibraryDesktop.Models;

namespace LibraryDesktop;

public partial class MainWindow : Window
{
    private readonly ApiService _api = new();

    public MainWindow()
    {
        InitializeComponent();
        Opened += async (_, _) => await LoadBooksAsync();
    }

    private async Task LoadBooksAsync(bool keepStatus = false)
    {
        try
        {
            var books = await _api.GetBooksAsync();
            BooksGrid.ItemsSource = books;
            if (!keepStatus)
                StatusText.Text = $"Загружено книг: {books.Count}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка подключения к API: {ex.Message}";
        }
    }

    private async void Refresh_Click(object? sender, RoutedEventArgs e)
        => await LoadBooksAsync();

    private async void Issue_Click(object? sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem is not BookDto book)
        {
            StatusText.Text = "Выберите книгу в таблице.";
            return;
        }
        if (!int.TryParse(ReaderBox.Text, out int readerId))
        {
            StatusText.Text = "Введите корректный числовой ID читателя.";
            return;
        }
        try
        {
            var msg = await _api.IssueBookAsync(book.Id, readerId, DateTime.Today.AddDays(14));
            await LoadBooksAsync(keepStatus: true);
            StatusText.Text = msg;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка выдачи: {ex.Message}";
        }
    }

    private async void Return_Click(object? sender, RoutedEventArgs e)
    {
        if (BooksGrid.SelectedItem is not BookDto book)
        {
            StatusText.Text = "Выберите книгу в таблице.";
            return;
        }
        try
        {
            var loans = await _api.GetLoansAsync();
            var activeLoan = loans.LastOrDefault(l => l.BookId == book.Id && string.IsNullOrEmpty(l.ReturnDate));
            if (activeLoan == null)
            {
                StatusText.Text = $"Для книги «{book.Title}» нет активной выдачи.";
                return;
            }
            var msg = await _api.ReturnBookAsync(activeLoan.Id);
            await LoadBooksAsync(keepStatus: true);
            StatusText.Text = msg;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка возврата: {ex.Message}";
        }
    }
}