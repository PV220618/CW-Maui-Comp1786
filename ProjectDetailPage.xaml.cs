using ExpenseTrackerMaui.Models;
using ExpenseTrackerMaui.Services;
using ExpenseTrackerMaui.ViewModels;

namespace ExpenseTrackerMaui.Views;

public partial class ProjectDetailPage : ContentPage
{
    private readonly ProjectDetailViewModel _viewModel;
    private readonly ApiService _apiService;
    private readonly FavouriteService _favouriteService;
    private readonly ProjectDto _project;

    public ProjectDetailPage(ProjectDto project, ApiService apiService, FavouriteService favouriteService)
    {
        InitializeComponent();

        _project = project;
        _apiService = apiService;
        _favouriteService = favouriteService;

        _viewModel = new ProjectDetailViewModel(project, apiService, favouriteService);
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await _viewModel.LoadExpensesAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.ToString(), "OK");
        }
    }

    private async void OnAddExpenseClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddExpensePage(_project, _apiService, _favouriteService));
    }

    private async void OnDeleteExpenseClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is ExpenseDto expense)
        {
            bool confirm = await DisplayAlert(
                "Confirm Delete",
                $"Delete expense {expense.ExpenseCode}?",
                "Yes",
                "No"
            );

            if (!confirm)
                return;

            bool success = await _apiService.DeleteExpenseAsync(expense.Id);

            if (success)
            {
                await DisplayAlert("Success", "Expense deleted successfully", "OK");
                await _viewModel.LoadExpensesAsync();
            }
            else
            {
                await DisplayAlert("Error", "Failed to delete expense", "OK");
            }
        }
    }

    private async void OnEditExpenseClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is ExpenseDto expense)
        {
            await Navigation.PushAsync(new AddExpensePage(_project, _apiService, _favouriteService, expense));
        }
    }
}