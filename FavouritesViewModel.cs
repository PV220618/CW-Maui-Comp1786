using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ExpenseTrackerMaui.Models;
using ExpenseTrackerMaui.Services;

namespace ExpenseTrackerMaui.ViewModels;

public class FavouritesViewModel : INotifyPropertyChanged
{
    private readonly ApiService _apiService;
    private readonly FavouriteService _favouriteService;

    public ObservableCollection<ProjectDto> FavouriteProjects { get; } = new();

    public Command LoadFavouritesCommand { get; }

    public FavouritesViewModel(ApiService apiService, FavouriteService favouriteService)
    {
        _apiService = apiService;
        _favouriteService = favouriteService;
        LoadFavouritesCommand = new Command(async () => await LoadAsync());
    }

    public async Task LoadAsync()
    {
        FavouriteProjects.Clear();

        var allProjects = await _apiService.GetProjectsAsync();
        var favouriteIds = _favouriteService.GetFavouriteIds();

        foreach (var project in allProjects.Where(p => favouriteIds.Contains(p.Id)))
        {
            FavouriteProjects.Add(project);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}