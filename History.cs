class History
{
    

    public static List<SalaryData> history = [];

    public static void Add(SalaryData data)
    {
        for (int i = 0; i < history.Count; i++)
        {
            if (string.Equals(history[i].CalculationDate, data.CalculationDate, StringComparison.OrdinalIgnoreCase))
            {
                history[i].Salary = Math.Round(data.Salary, 2);
                history[i].Bonus = data.Bonus;
                history[i].Fines = data.Fines;
                history[i].TotalSalary = data.TotalSalary;
                history[i].CalculationDate = data.CalculationDate;
                return;
            }
        }

        if (history.Count > 6)
        {
            history.RemoveAt(0);
        }

        data.Salary = Math.Round(data.Salary, 2);
        history.Add(data);
    }

    public static void Compare(string firstMonth, string secondMonth)
    {
        SalaryData first = null;
        SalaryData second = null;

        foreach (var s in history)
        {
            if (string.Equals(s.CalculationDate, firstMonth, StringComparison.OrdinalIgnoreCase))
                first = s;
            if (string.Equals(s.CalculationDate, secondMonth, StringComparison.OrdinalIgnoreCase))
                second = s;
        }

        if (first == null || second == null)
        {
            Console.WriteLine("Одна или обе записи отсутствуют.");
            return;
        }

        

        first.ShowInfo();
        second.ShowInfo();
    }


    public static void View()
    {
        Console.WriteLine("[");
        for (int i = 0; i < history.Count; i++)
        {
            Console.WriteLine($"  {history[i].CalculationDate}: {history[i].TotalSalary:F2}");
        }
        Console.WriteLine("]");
    }
    public static void FindByMonth(string month)
    {
        bool found = false;
        for (int i = 0; i < history.Count; i++)
        {
            if (string.Equals(history[i].CalculationDate, month, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"  {history[i].CalculationDate}: {history[i].TotalSalary:F2}");
                found = true;
                break;
            }
        }

        if (!found)
        {
            Console.WriteLine("Записи не существует");
        }
    }

    public static void Analyze()
    {
        if (history.Count == 0)
        {
            Console.WriteLine("История пустая");
            return;
        }

        double maxSalary = history[0].TotalSalary;
        double minSalary = history[0].TotalSalary;
        double sum = 0;

        for (int i = 0; i < history.Count; i++)
        {
            double s = history[i].TotalSalary;
            if (s > maxSalary) maxSalary = s;
            if (s < minSalary) minSalary = s;
            sum += s;
        }

        double average = Math.Round(sum / history.Count, 2);

        Console.WriteLine($"Максимальная зарплата: {maxSalary:F2}");
        Console.WriteLine($"Минимальная зарплата: {minSalary:F2}");
        Console.WriteLine($"Средняя зарплата: {average:F2}");

        if (history.Count >= 2)
        {
            double last = history[history.Count - 1].TotalSalary;
            double prev = history[history.Count - 2].TotalSalary;
            double change = Math.Round((last - prev) / prev * 100, 2);

            string val = change > 0 ? "+" + change + " %" :
                         change < 0 ? change + " %" : "0 %";

            Console.WriteLine($"Изменение двух последних зарплат: {val}");
        }
        else
        {
            Console.WriteLine("Недостаточно данных для анализа изменений");
        }
    }

}