using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ExpenseTrackerMaui.Models;
using ExpenseTrackerMaui.Services;

namespace ExpenseTrackerMaui.ViewModels;

public class ProjectsViewModel : INotifyPropertyChanged
{
    private readonly ApiService _apiService;

    public ObservableCollection<ProjectDto> Projects { get; } = new();

    public List<string> StatusOptions { get; } = new()
    {
        "",
        "Active",
        "Completed",
        "On Hold"
    };

    private string _searchName = string.Empty;
    public string SearchName
    {
        get => _searchName;
        set
        {
            _searchName = value;
            OnPropertyChanged();
        }
    }

    private string _searchDateText = string.Empty;
    public string SearchDateText
    {
        get => _searchDateText;
        set
        {
            _searchDateText = value;
            OnPropertyChanged();
        }
    }

    private string _selectedStatus = string.Empty;
    public string SelectedStatus
    {
        get => _selectedStatus;
        set
        {
            _selectedStatus = value;
            OnPropertyChanged();
        }
    }

    public ProjectsViewModel(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<string> LoadProjectsAsync()
    {
        Projects.Clear();

        var items = await _apiService.GetProjectsAsync();

        foreach (var item in items)
            Projects.Add(item);

        return $"Loaded {Projects.Count} projects";
    }

    public async Task<string> SearchProjectsAsync()
    {
        Projects.Clear();

        var items = await _apiService.SearchProjectsAsync(
            SearchName ?? "",
            SearchDateText ?? ""
        );

        IEnumerable<ProjectDto> filtered = items;

        if (!string.IsNullOrWhiteSpace(SelectedStatus))
            filtered = filtered.Where(p => p.Status == SelectedStatus);

        foreach (var item in filtered)
            Projects.Add(item);

        return $"Found {Projects.Count} projects";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}