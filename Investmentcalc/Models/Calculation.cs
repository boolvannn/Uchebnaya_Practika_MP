namespace Investmentcalc.Models;

public class Calculation
{
    public string Id { get; set; }
    public string UserId { get; set; }
    public string Name { get; set; }
    public double InitialAmount { get; set; }
    public double MonthlyContribution { get; set; }
    public double AnnualReturn { get; set; }
    public int Period { get; set; }
    public DateTime CreatedDate { get; set; }

    public string DisplayInfo => $"{InitialAmount:N0} ₽ • {AnnualReturn}% • {Period} лет";
}
