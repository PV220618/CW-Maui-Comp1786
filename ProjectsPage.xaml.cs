using ExpenseTrackerMaui.Models;
using ExpenseTrackerMaui.Services;
using ExpenseTrackerMaui.ViewModels;

namespace ExpenseTrackerMaui.Views;

public partial class ProjectsPage : ContentPage
{
    private readonly ApiService _apiService;
    private readonly FavouriteService _favouriteService;
    private readonly ProjectsViewModel _viewModel;

    public ProjectsPage(ApiService apiService, FavouriteService favouriteService)
    {
        InitializeComponent();
        _apiService = apiService;
        _favouriteService = favouriteService;
        _viewModel = new ProjectsViewModel(apiService);
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
    }

    private async void OnLoadAllClicked(object sender, EventArgs e)
    {
        try
        {
            var message = await _viewModel.LoadProjectsAsync();
            await DisplayAlert("Load All", message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.ToString(), "OK");
        }
    }

    private async void OnSearchClicked(object sender, EventArgs e)
    {
        try
        {
            var message = await _viewModel.SearchProjectsAsync();
            await DisplayAlert("Search", message, "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.ToString(), "OK");
        }
    }

    private async void OnOpenDetailClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is ProjectDto project)
        {
            await Navigation.PushAsync(new ProjectDetailPage(project, _apiService, _favouriteService));
        }
    }
}