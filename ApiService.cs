using System.Net.Http.Json;
using ExpenseTrackerMaui.Models;

namespace ExpenseTrackerMaui.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://10.0.2.2:5198/")
        };
    }

    public async Task<List<ProjectDto>> GetProjectsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<ProjectDto>>("api/projects")
               ?? new List<ProjectDto>();
    }

    public async Task<bool> UpdateExpenseAsync(int expenseId, ExpenseDto expense)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/projects/expenses/{expenseId}", expense);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteExpenseAsync(int expenseId)
    {
        var response = await _httpClient.DeleteAsync($"api/projects/expenses/{expenseId}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<ProjectDto>> SearchProjectsAsync(string name, string date)
    {
        string url =
            $"api/projects/search?name={Uri.EscapeDataString(name ?? string.Empty)}&date={Uri.EscapeDataString(date ?? string.Empty)}";

        return await _httpClient.GetFromJsonAsync<List<ProjectDto>>(url)
               ?? new List<ProjectDto>();
    }

    public async Task<List<ExpenseDto>> GetExpensesByProjectAsync(int projectId)
    {
        return await _httpClient.GetFromJsonAsync<List<ExpenseDto>>($"api/projects/{projectId}/expenses")
               ?? new List<ExpenseDto>();
    }

    public async Task<bool> AddExpenseAsync(int projectId, ExpenseDto expense)
    {
        var response = await _httpClient.PostAsJsonAsync($"api/projects/{projectId}/expenses", expense);
        return response.IsSuccessStatusCode;
    }
}