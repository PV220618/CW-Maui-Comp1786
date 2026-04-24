using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ExpenseTrackerMaui.Models;
using ExpenseTrackerMaui.Services;

namespace ExpenseTrackerMaui.ViewModels;

public class ProjectDetailViewModel : INotifyPropertyChanged
{
    private readonly ApiService _apiService;
    private readonly FavouriteService _favouriteService;

    public ProjectDto Project { get; }

    private ObservableCollection<ExpenseDto> _expenses = new();
    public ObservableCollection<ExpenseDto> Expenses
    {
        get => _expenses;
        set
        {
            _expenses = value;
            OnPropertyChanged();
        }
    }

    public string RemainingBudgetText => $"Remaining Budget: {Project.Budget - Project.TotalExpense}";

    private bool _isFavourite;
    public bool IsFavourite
    {
        get => _isFavourite;
        set
        {
            _isFavourite = value;
            OnPropertyChanged();
        }
    }

    public Command ToggleFavouriteCommand { get; }

    public ProjectDetailViewModel(ProjectDto project, ApiService apiService, FavouriteService favouriteService)
    {
        Project = project;
        _apiService = apiService;
        _favouriteService = favouriteService;

        IsFavourite = _favouriteService.IsFavourite(project.Id);
        ToggleFavouriteCommand = new Command(ToggleFavourite);
    }

    public async Task LoadExpensesAsync()
    {
        var items = await _apiService.GetExpensesByProjectAsync(Project.Id);
        Expenses = new ObservableCollection<ExpenseDto>(items);

        OnPropertyChanged(nameof(RemainingBudgetText));
    }

    private void ToggleFavourite()
    {
        _favouriteService.ToggleFavourite(Project.Id);
        IsFavourite = _favouriteService.IsFavourite(Project.Id);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}