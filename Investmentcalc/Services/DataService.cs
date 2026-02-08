using Investmentcalc.Models;
using System.Text.Json;

namespace Investmentcalc.Services;

public class DataService
{
    private readonly string _usersFilePath;
    private readonly string _calculationsFilePath;

    public DataService()
    {
        var appDataPath = FileSystem.AppDataDirectory;
        _usersFilePath = Path.Combine(appDataPath, "users.json");
        _calculationsFilePath = Path.Combine(appDataPath, "calculations.json");
    }

    // Работа с пользователями
    public async Task<List<User>> GetAllUsers()
    {
        if (!File.Exists(_usersFilePath))
            return new List<User>();

        var json = await File.ReadAllTextAsync(_usersFilePath);
        return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
    }

    private async Task SaveUsers(List<User> users)
    {
        var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_usersFilePath, json);
    }

    public async Task<bool> RegisterUser(string name, string email, string password)
    {
        var users = await GetAllUsers();
        
        if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            return false;

        var newUser = new User
        {
            Id = Guid.NewGuid().ToString(),
            Name = name,
            Email = email,
            Password = password, // В реальном приложении нужно хешировать пароль!
            CreatedDate = DateTime.Now
        };

        users.Add(newUser);
        await SaveUsers(users);
        return true;
    }

    public async Task<User> AuthenticateUser(string email, string password)
    {
        var users = await GetAllUsers();
        return users.FirstOrDefault(u => 
            u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && 
            u.Password == password);
    }

    // Работа с расчётами
    public async Task<List<Calculation>> GetAllCalculations()
    {
        if (!File.Exists(_calculationsFilePath))
            return new List<Calculation>();

        var json = await File.ReadAllTextAsync(_calculationsFilePath);
        return JsonSerializer.Deserialize<List<Calculation>>(json) ?? new List<Calculation>();
    }

    private async Task SaveCalculations(List<Calculation> calculations)
    {
        var json = JsonSerializer.Serialize(calculations, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_calculationsFilePath, json);
    }

    public async Task<List<Calculation>> GetUserCalculations(string userId)
    {
        var allCalculations = await GetAllCalculations();
        return allCalculations.Where(c => c.UserId == userId)
                            .OrderByDescending(c => c.CreatedDate)
                            .ToList();
    }

    public async Task SaveCalculation(Calculation calculation)
    {
        var calculations = await GetAllCalculations();
        calculations.Add(calculation);
        await SaveCalculations(calculations);
    }

    public async Task DeleteCalculation(string calculationId)
    {
        var calculations = await GetAllCalculations();
        calculations.RemoveAll(c => c.Id == calculationId);
        await SaveCalculations(calculations);
    }

    public async Task<Calculation> GetCalculation(string calculationId)
    {
        var calculations = await GetAllCalculations();
        return calculations.FirstOrDefault(c => c.Id == calculationId);
    }
}
