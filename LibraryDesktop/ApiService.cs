using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using LibraryDesktop.Models;

namespace LibraryDesktop;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(string baseUrl = "https://localhost:62629")
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };
        _http = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<List<BookDto>> GetBooksAsync()
        => await _http.GetFromJsonAsync<List<BookDto>>("/api/Books") ?? new();

    public async Task<List<LoanDto>> GetLoansAsync()
        => await _http.GetFromJsonAsync<List<LoanDto>>("/api/Loans") ?? new();

    public async Task<string> IssueBookAsync(int bookId, int readerId, DateTime dueDate)
    {
        var url = $"/api/Loans/issue?bookId={bookId}&readerId={readerId}&dueDate={dueDate:yyyy-MM-dd}";
        var resp = await _http.PostAsync(url, null);
        var body = await resp.Content.ReadAsStringAsync();
        return resp.IsSuccessStatusCode ? $"Книга ID={bookId} выдана читателю ID={readerId} до {dueDate:dd.MM.yyyy}" : $"Ошибка: {resp.StatusCode} {body}";
    }

    public async Task<string> ReturnBookAsync(int loanId)
    {
        var resp = await _http.PostAsync($"/api/Loans/return?loanId={loanId}", null);
        var body = await resp.Content.ReadAsStringAsync();
        return resp.IsSuccessStatusCode ? $"Выдача ID={loanId} закрыта (книга возвращена)" : $"Ошибка: {resp.StatusCode} {body}";
    }
}