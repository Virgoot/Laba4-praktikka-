using System.ComponentModel;
using System.Reflection.Metadata.Ecma335;
class Program
{
    

    static void Main()
    {
       
        
        bool isRunning = true;
        while (isRunning)
        {
            
            PrintMenu();

            if (!int.TryParse(Console.ReadLine(), out int userInput))
            {
                Console.WriteLine("Ошибка: введите число!");
                continue;
            }

            switch (userInput)
            {
                case 1:
                    double salary = ParsingDouble("Введите зарплату: ");
                    int days = ParsingInt("Введите количество рабочих дней: ");
                    int nightWatches = ParsingInt("Введите количество ночных смен");
                    int overworkedHours = ParsingInt("Введите количество переработанных часов: ");
                    int expirience = ParsingInt("Введите стаж: ");
                    int fines = ParsingInt("Введите количество штрафов: ");
                    
                    SalaryCalculator.Calculate(salary, days, nightWatches, overworkedHours, expirience, fines);

                    Console.WriteLine("Зарплата расчитана!");
                    break;
                case 2:
                    History.View();
                    break;
                case 3:
                    History.Analyze();
                    break;
                case 4:
                    string searchMonth = Console.ReadLine();
                    History.FindByMonth(searchMonth);
                    break;
                case 5:
                    Console.WriteLine("Введите первый месяц: ");
                    string firstMonth = Console.ReadLine();
                    Console.WriteLine("Введите второй месяц: ");
                    string secondMonth = Console.ReadLine();

                    History.Compare(firstMonth, secondMonth);
                    break;
                case 6:
                    isRunning = Exit();
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }

    static void PrintMenu()
    {
        Console.WriteLine("1. Рассчитать зарплату");
        Console.WriteLine("2. Посмотреть историю");
        Console.WriteLine("3. Анализ зарплат");
        Console.WriteLine("4. Поиск зарплаты");
        Console.WriteLine("5. Сравнение зарплат");
        Console.WriteLine("6. Выход");
        
    }

    static bool Exit()
    {
        Console.WriteLine("Вы уверены? (д/н)");
        string input = Console.ReadLine()?.ToLower();
        
        return input != "д"; 
    }



    static int ParsingInt(string text)
    {
        int result;
        do
        {
            Console.Write($"{text}: ");
        } while (!int.TryParse(Console.ReadLine(), out result));

        return result;
    }

    

    static double ParsingDouble(string text)
    {
        double result;
        do
        {
            Console.Write($"{text}: ");
        } while (!double.TryParse(Console.ReadLine(), out result));

        return result;
    }

    

}