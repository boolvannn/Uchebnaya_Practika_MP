using Investmentcalc.Models;
using Investmentcalc.Services;
using System.Collections.ObjectModel;

namespace Investmentcalc;

public partial class ProfilePage : ContentPage
{
    private readonly User _currentUser;
    private readonly DataService _dataService;
    private ObservableCollection<Calculation> _calculations;

    public ProfilePage(User user)
    {
        InitializeComponent();
        _currentUser = user;
        _dataService = new DataService();
        _calculations = new ObservableCollection<Calculation>();

        UserEmailLabel.Text = user.Email;
        LoadCalculations();
    }

    private async void LoadCalculations()
    {
        var calculations = await _dataService.GetUserCalculations(_currentUser.Id);
        _calculations.Clear();

        foreach (var calc in calculations)
        {
            _calculations.Add(calc);
        }

        CalculationsList.ItemsSource = _calculations;
        SavedCalculationsHeader.Text = $"Сохранённые расчёты ({_calculations.Count})";
        EmptyStateLayout.IsVisible = _calculations.Count == 0;
    }

    private void OnCalculatorTabTapped(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private void OnProfileTabTapped(object sender, EventArgs e)
    {
        CalculatorTabButton.BackgroundColor = Color.FromArgb("#E5E7EB");
        ProfileTab.BackgroundColor = Colors.White;
    }

    private async void OnCreateNewCalculationClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnCalculationTapped(object sender, EventArgs e)
    {
        if (sender is Frame frame && frame.BindingContext is Calculation calculation)
        {
            // Здесь можно открыть калькулятор с предзаполненными значениями
            await DisplayAlert("Расчёт",
                $"Название: {calculation.Name}\n" +
                $"Начальная сумма: {calculation.InitialAmount:N0}\n" +
                $"Ежемесячный взнос: {calculation.MonthlyContribution:N0}\n" +
                $"Годовая доходность: {calculation.AnnualReturn}%\n" +
                $"Период: {calculation.Period} лет",
                "ОК");
        }
    }

    private async void OnDeleteCalculation(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.BindingContext is Calculation calculation)
        {
            bool confirm = await DisplayAlert("Удаление",
                $"Удалить расчёт '{calculation.Name}'?",
                "Удалить", "Отмена");

            if (confirm)
            {
                await _dataService.DeleteCalculation(calculation.Id);
                _calculations.Remove(calculation);
                SavedCalculationsHeader.Text = $"Сохранённые расчёты ({_calculations.Count})";
                EmptyStateLayout.IsVisible = _calculations.Count == 0;
            }
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Выход",
            "Вы уверены, что хотите выйти?",
            "Выйти", "Отмена");

        if (confirm)
        {
            // Вернуться на страницу входа
            await Navigation.PopToRootAsync();
        }
    }
}
