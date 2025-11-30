using System.Diagnostics.Contracts;
using System.Dynamic;

class SalaryData
{
    public double Salary { get; set; }
    public int WorkDays {get; set;}

    public int NightWatches {get; set;}
    public int OverWorkedHoursPayment {get;} = 300; 

    public double Taxes {get;} = 0.13;

    public int OverworkedHours {get; set;}

    public int Expirience {get; set;}
    public double Bonus {get; set;}

    public double Fines {get; set;}

    public double TotalSalary {get; set;}
    
    public string CalculationDate {get; set;}
    
    public void ShowInfo()
    {
        Console.WriteLine("===============================================");
        Console.WriteLine( 
            $"Дата расчёта: {CalculationDate}\n" +
            $"Оклад: {Salary}\n" +
            $"Рабочие дни: {WorkDays}\n" +
            $"Ночные смены: {NightWatches}\n" +
            $"Сверхурочные часы: {OverworkedHours}\n" +
            $"Ставка за переработку: {OverWorkedHoursPayment}\n" +
            $"Премия: {Bonus}\n" +
            $"Штрафы: {Fines}\n" +
            $"Налоги: {Taxes}\n" +
            $"Итого: {TotalSalary}"
        );
        Console.WriteLine("===============================================");
    }
}