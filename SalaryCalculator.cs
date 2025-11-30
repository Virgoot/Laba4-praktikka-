using System.Data;

class SalaryCalculator
{
    static string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", 
                                "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };

    public static void  Calculate(double salary, int workDays, int nightWatches, int overworkedHours, int expirience, int fines)
    {
        SalaryData data = new SalaryData
        {
            Salary = salary,
            WorkDays = workDays,
            OverworkedHours = overworkedHours, 
            NightWatches = nightWatches,
            Fines = fines,
            Expirience = expirience,
        };

        ApplyBonuses(data);
        ApplyPenalties(data);
        ApplyTaxes(data);

        string month;
        bool valid = false;
        do
        {
            Console.WriteLine("Введите месяц: ");
            month = Console.ReadLine();

            valid = false;
            for (int i = 0; i < months.Length; i++)
            {
                if (string.Equals(month, months[i], StringComparison.OrdinalIgnoreCase))
                {
                    valid = true;
                    break; 
                }
            }

            if (!valid)
                Console.WriteLine("Введите правильно название месяца:");

        } while (!valid);

        data.CalculationDate = month;

        History.Add(data);

    }    

    private static void ApplyBonuses(SalaryData data)
    {
        double experienceBonus = 0;
        if (data.Expirience > 10)
            experienceBonus = 0.2 * data.Salary;
        else if (data.Expirience > 5)
            experienceBonus = 0.1 * data.Salary;

        double nightWatchPayment = 500; 
        double nightWatchesSalary = nightWatchPayment * data.NightWatches;

        double overworkedHoursSalary = data.OverworkedHours * data.OverWorkedHoursPayment;

        data.Bonus = Math.Round(experienceBonus + nightWatchesSalary + overworkedHoursSalary, 2);
        data.TotalSalary = Math.Round(data.Salary + data.Bonus, 2);
    }

    private static void ApplyPenalties(SalaryData data)
    {
        if (data.Fines > 0)
        {
            data.TotalSalary -= 0.15 * data.TotalSalary;
        }
    }

    private static void ApplyTaxes(SalaryData data)
    {
        data.TotalSalary -= data.TotalSalary * data.Taxes;
    }

    
}