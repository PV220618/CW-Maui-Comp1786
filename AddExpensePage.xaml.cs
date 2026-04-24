using ExpenseTrackerMaui.Models;
using ExpenseTrackerMaui.Services;

namespace ExpenseTrackerMaui.Views;

public partial class AddExpensePage : ContentPage
{
    private readonly ProjectDto _project;
    private readonly ApiService _apiService;
    private readonly FavouriteService _favouriteService;
    private readonly ExpenseDto? _editingExpense;

    public AddExpensePage(ProjectDto project, ApiService apiService, FavouriteService favouriteService, ExpenseDto? editingExpense = null)
    {
        InitializeComponent();
        _project = project;
        _apiService = apiService;
        _favouriteService = favouriteService;
        _editingExpense = editingExpense;

        ExpenseDatePicker.Date = DateTime.Today;

        if (_editingExpense != null)
        {
            Title = "Edit Expense";

            ExpenseCodeEntry.Text = _editingExpense.ExpenseCode;
            AmountEntry.Text = _editingExpense.Amount.ToString();
            ClaimantEntry.Text = _editingExpense.Claimant;
            DescriptionEntry.Text = _editingExpense.Description;
            LocationEntry.Text = _editingExpense.Location;

            if (DateTime.TryParse(_editingExpense.ExpenseDate, out var parsedDate))
                ExpenseDatePicker.Date = parsedDate;

            CurrencyPicker.SelectedItem = _editingExpense.Currency;
            ExpenseTypePicker.SelectedItem = _editingExpense.ExpenseType;
            PaymentMethodPicker.SelectedItem = _editingExpense.PaymentMethod;
            PaymentStatusPicker.SelectedItem = _editingExpense.PaymentStatus;
        }
    }

    private async void OnSaveExpenseClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ExpenseCodeEntry.Text)
            || string.IsNullOrWhiteSpace(AmountEntry.Text)
            || CurrencyPicker.SelectedIndex == -1
            || ExpenseTypePicker.SelectedIndex == -1
            || PaymentMethodPicker.SelectedIndex == -1
            || string.IsNullOrWhiteSpace(ClaimantEntry.Text)
            || PaymentStatusPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Validation", "Please complete all required fields", "OK");
            return;
        }

        if (!double.TryParse(AmountEntry.Text, out double amount) || amount <= 0)
        {
            await DisplayAlert("Validation", "Amount must be greater than 0", "OK");
            return;
        }

        var expense = new ExpenseDto
        {
            Id = _editingExpense?.Id ?? 0,
            ProjectId = _project.Id,
            ExpenseCode = ExpenseCodeEntry.Text ?? "",
            ExpenseDate = $"{ExpenseDatePicker.Date:yyyy-MM-dd}",
            Amount = amount,
            Currency = CurrencyPicker.SelectedItem?.ToString() ?? "",
            ExpenseType = ExpenseTypePicker.SelectedItem?.ToString() ?? "",
            PaymentMethod = PaymentMethodPicker.SelectedItem?.ToString() ?? "",
            Claimant = ClaimantEntry.Text ?? "",
            PaymentStatus = PaymentStatusPicker.SelectedItem?.ToString() ?? "",
            Description = DescriptionEntry.Text,
            Location = LocationEntry.Text
        };


        bool success;

        if (_editingExpense == null)
        {
            success = await _apiService.AddExpenseAsync(_project.Id, expense);
        }
        else
        {
            success = await _apiService.UpdateExpenseAsync(_editingExpense.Id, expense);
        }

        if (success)
        {
            await DisplayAlert("Success", _editingExpense == null ? "Expense added successfully" : "Expense updated successfully", "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Error", _editingExpense == null ? "Failed to add expense" : "Failed to update expense", "OK");
        }
    }
}