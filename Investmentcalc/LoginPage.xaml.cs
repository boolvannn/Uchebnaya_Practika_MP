using Investmentcalc.Services;
using Investmentcalc.Models;

namespace Investmentcalc;

public partial class LoginPage : ContentPage
{
    private readonly DataService _dataService;

    public LoginPage()
    {
        InitializeComponent();
        _dataService = new DataService();
    }

    private void OnLoginTabTapped(object sender, EventArgs e)
    {
        // Переключение на форму входа
        LoginTab.BackgroundColor = Colors.White;
        RegisterTab.BackgroundColor = Color.FromArgb("#E5E7EB");
        LoginForm.IsVisible = true;
        RegisterForm.IsVisible = false;
    }

    private void OnRegisterTabTapped(object sender, EventArgs e)
    {
        // Переключение на форму регистрации
        LoginTab.BackgroundColor = Color.FromArgb("#E5E7EB");
        RegisterTab.BackgroundColor = Colors.White;
        LoginForm.IsVisible = false;
        RegisterForm.IsVisible = true;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var email = LoginEmail.Text?.Trim();
        var password = LoginPassword.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Ошибка", "Заполните все поля", "ОК");
            return;
        }

        var user = await _dataService.AuthenticateUser(email, password);
        if (user != null)
        {
            // Успешный вход
            await Navigation.PushAsync(new CalculatorPage(user));
        }
        else
        {
            await DisplayAlert("Ошибка", "Неверный email или пароль", "ОК");
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        var name = RegisterName.Text?.Trim();
        var email = RegisterEmail.Text?.Trim();
        var password = RegisterPassword.Text;

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Ошибка", "Заполните все поля", "ОК");
            return;
        }

        var success = await _dataService.RegisterUser(name, email, password);
        if (success)
        {
            await DisplayAlert("Успех", "Регистрация успешна! Теперь войдите в систему", "ОК");
            OnLoginTabTapped(null, null);
            LoginEmail.Text = email;
        }
        else
        {
            await DisplayAlert("Ошибка", "Пользователь с таким email уже существует", "ОК");
        }
    }
}
