using Investmentcalc.Models;
using Investmentcalc.Services;
using Microsoft.Maui.Graphics;
using Microcharts;
using SkiaSharp;
using System.Collections.ObjectModel;
using Microcharts.Maui;

namespace Investmentcalc;

public partial class CalculatorPage : ContentPage
{
    private readonly User _currentUser;
    private readonly DataService _dataService;
    private ObservableCollection<YearlyData> _yearlyDataList;
    private List<double> _chartData;
    private readonly PdfService _pdfService;

    public CalculatorPage(User user)
    {
        InitializeComponent();
        _currentUser = user;
        _dataService = new DataService();
        _pdfService = new PdfService();
        _yearlyDataList = new ObservableCollection<YearlyData>();
    }

    private void OnCalculatorTabTapped(object sender, EventArgs e)
    {
        CalculatorTab.BackgroundColor = Colors.White;
        ProfileTabButton.BackgroundColor = Color.FromArgb("#E5E7EB");
    }

    private void OnProfileTabTapped(object sender, EventArgs e)
    {
        OnProfileClicked(sender, e);
    }

    private async void OnProfileClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProfilePage(_currentUser));
    }

    private void OnParameterChanged(object sender, TextChangedEventArgs e)
    {
        // Скрыть результаты при изменении параметров
        ChartSection.IsVisible = false;
        TableSection.IsVisible = false;
        ResultSection.IsVisible = false;
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        try
        {
            var initial = double.Parse(InitialAmount.Text);
            var monthly = double.Parse(MonthlyContribution.Text);
            var returnRate = double.Parse(AnnualReturn.Text) / 100;
            var years = int.Parse(Period.Text);

            CalculateInvestment(initial, monthly, returnRate, years);

            ChartSection.IsVisible = true;
            TableSection.IsVisible = true;
            ResultSection.IsVisible = true;
        }
        catch
        {
            DisplayAlert("Ошибка", "Проверьте правильность введённых данных", "ОК");
        }
    }

    private void CalculateInvestment(double initial, double monthly, double returnRate, int years)
    {
        _yearlyDataList.Clear();
        _chartData = new List<double>();

        double balance = initial;
        double totalContributions = initial;
        _chartData.Add(balance);

        for (int year = 1; year <= years; year++)
        {
            double yearStartBalance = balance;
            double yearContributions = 0;

            for (int month = 1; month <= 12; month++)
            {
                balance += monthly;
                yearContributions += monthly;
                balance *= (1 + returnRate / 12);
            }

            totalContributions += yearContributions;
            double returns = balance - totalContributions;

            _yearlyDataList.Add(new YearlyData
            {
                Year = year,
                Total = $"{balance:N0}",
                Contribution = $"{yearContributions:N0}",
                Returns = $"{returns:N0}"
            });

            _chartData.Add(balance);
        }

        YearlyDataTable.ItemsSource = _yearlyDataList;
        DrawChart();
    }

    private void DrawChart()
    {
        var entries = new List<ChartEntry>();

        // Показываем только каждый год (не каждый месяц)
        for (int i = 0; i < _chartData.Count; i++)
        {
            entries.Add(new ChartEntry((float)_chartData[i])
            {
                Label = i == 0 || i == _chartData.Count - 1 ? $"{i}" : "", // Показываем только первый и последний
                ValueLabel = "", // Убираем подписи значений чтобы не наложились
                Color = SKColor.Parse("#2196F3")
            });
        }

        ChartView.Chart = new LineChart
        {
            Entries = entries,
            LineMode = LineMode.Straight,
            PointMode = PointMode.None, // Убираем точки
            BackgroundColor = SKColors.White,
            LabelOrientation = Orientation.Horizontal, // Горизонтальные подписи
            ValueLabelOrientation = Orientation.Horizontal,
            LabelTextSize = 24,
            MinValue = 0,
            MaxValue = (float)_chartData.Max() * 1.1f // Добавляем 10% сверху для красоты
        };
    }

    private void OnShowChartClicked(object sender, EventArgs e)
    {
        ChartButton.BackgroundColor = Color.FromArgb("#6B7280");
        ChartButton.TextColor = Colors.White;
        TableButton.BackgroundColor = Color.FromArgb("#E5E7EB");
        TableButton.TextColor = Color.FromArgb("#374151");

        ChartSection.IsVisible = true;
        TableSection.IsVisible = false;
    }

    private void OnShowTableClicked(object sender, EventArgs e)
    {
        TableButton.BackgroundColor = Color.FromArgb("#6B7280");
        TableButton.TextColor = Colors.White;
        ChartButton.BackgroundColor = Color.FromArgb("#E5E7EB");
        ChartButton.TextColor = Color.FromArgb("#374151");

        ChartSection.IsVisible = false;
        TableSection.IsVisible = true;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Показать модальное окно для ввода названия
        string calculationName = await DisplayPromptAsync(
            "Сохранить расчёт",
            "Название расчёта",
            placeholder: "Name_Of_Calculations",
            maxLength: 50
        );

        if (!string.IsNullOrWhiteSpace(calculationName))
        {
            var calculation = new Calculation
            {
                Id = Guid.NewGuid().ToString(),
                UserId = _currentUser.Id,
                Name = calculationName,
                InitialAmount = double.Parse(InitialAmount.Text),
                MonthlyContribution = double.Parse(MonthlyContribution.Text),
                AnnualReturn = double.Parse(AnnualReturn.Text),
                Period = int.Parse(Period.Text),
                CreatedDate = DateTime.Now
            };

            await _dataService.SaveCalculation(calculation);
            await DisplayAlert("Успех", "Расчёт сохранён", "ОК");
        }
    }

    private async void OnDownloadReportClicked(object sender, EventArgs e)
    {
        try
        {
            // Создаем временный объект расчёта
            var calculation = new Calculation
            {
                Name = "Текущий расчёт",
                InitialAmount = double.Parse(InitialAmount.Text),
                MonthlyContribution = double.Parse(MonthlyContribution.Text),
                AnnualReturn = double.Parse(AnnualReturn.Text),
                Period = int.Parse(Period.Text),
                CreatedDate = DateTime.Now
            };

            // Генерируем PDF
            var filePath = await _pdfService.GenerateCalculationReport(calculation, _yearlyDataList.ToList());

            // Показываем диалог сохранения
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Сохранить отчёт",
                File = new ShareFile(filePath)
            });

            await DisplayAlert("Успех", "Отчёт создан!", "ОК");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось создать отчёт: {ex.Message}", "ОК");
        }
    }
}
