using ExpenseTrackerMaui.Services;
using ExpenseTrackerMaui.ViewModels;

namespace ExpenseTrackerMaui.Views;

public partial class FavouriteProjectsPage : ContentPage
{
    private readonly FavouritesViewModel _viewModel;

    public FavouriteProjectsPage(ApiService apiService, FavouriteService favouriteService)
    {
        InitializeComponent();
        _viewModel = new FavouritesViewModel(apiService, favouriteService);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}