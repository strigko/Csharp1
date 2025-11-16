class TestClass
{
    static void TaskOne()
    {
        Console.WriteLine("|||Task1|||");
        Console.WriteLine("Enter num 1-100: ");
        int num = int.Parse(Console.ReadLine());
        if (num < 1 || num > 100)
        {
            Console.WriteLine("Error occurred. Ur num is out of range");
        }
        else if (num % 3 == 0 && num % 5 == 0)
        {
            Console.WriteLine("Fizz Buzz");
        }
        else if (num % 3 == 0)
        {
            Console.WriteLine("Fizz");
        }
        else if (num % 5 == 0)
        {
            Console.WriteLine("Buzz");
        }

        else{
            Console.WriteLine(num);
        }

    }
    static void TaskTwo()
    {
        Console.WriteLine("|||Task2|||");
        Console.WriteLine("Enter num: ");
        int num = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter percent to count: ");
        int percent = int.Parse(Console.ReadLine());
        double result = (double)num / 100 * percent;
        Console.WriteLine($"The result: {result}");
    }
    static void TaskThree()
    {
        Console.WriteLine("|||Task3|||");
        Console.Write("Enter 4 nums: ");
        Console.Write("Num1: ");
        string num1 = Console.ReadLine();
        Console.Write("Num2: ");
        string num2 = Console.ReadLine();
        Console.Write("Num3: ");
        string num3 = Console.ReadLine();
        Console.Write("Num4: ");
        string num4 = Console.ReadLine();
        string num5 = num1 + num2 + num3 + num4;
        Console.WriteLine(num5);
    }
    static void TaskFour()
    {
        Console.WriteLine("|||Task4|||");
        Console.Write("Enter 6 digit num: ");
        string input = Console.ReadLine();
        if(input.Length != 6)
        {
            Console.WriteLine("Error. U need to enter 6 digit num only!");
        }
        else
        {
            char[] digits = input.ToCharArray();

            Console.WriteLine("Enter pos1 to change(1-6)");
            int pos1 = int.Parse(Console.ReadLine()) - 1;
            Console.WriteLine("Enter pos2 to change(1-6)");
            int pos2 = int.Parse(Console.ReadLine()) - 1;

            char temp = digits[pos1];
            digits[pos1] = digits[pos2];
            digits[pos2] = temp;

            string result = new string(digits);
            Console.WriteLine("Result: {0}",  result);
        }
    }
    static void TaskFive()
    {
        Console.WriteLine("Enter date (dd.mm.yyyy): ");
        string input = Console.ReadLine();
        DateTime date = DateTime.ParseExact(input, "dd.MM.yyyy", null);

        string season = getSeason(date.Month);
        string dayOfWeek = date.DayOfWeek.ToString();

        Console.WriteLine($"{season} {dayOfWeek}");
    }

    static string getSeason(int month) {
        return month switch
        {
            12 or 1 or 2 => "Winter",
            3 or 4 or 5 => "Spring",
            6 or 7 or 8 => "Summer",
            _ => "Autumn"
        };
    }
    static void TaskSix()
    {
            Console.WriteLine("Enter what u what to convert(1-2): ");
            Console.WriteLine("1) C to F");
            Console.WriteLine("2) F to C");
            int choice = int.Parse(Console.ReadLine());

            switch (choice) {
                case 1:
                    Console.Write("Enter C: ");
                    double celcius = double.Parse(Console.ReadLine());
                    double result = celcius * 1.8 + 32;
                    Console.WriteLine($"{celcius} C => {result} F");
                    break;
                case 2:
                    Console.Write("Enter F: ");
                    double fahrenheit = double.Parse(Console.ReadLine());
                    double result1 = (fahrenheit - 32) / 1.8;
                    Console.WriteLine($"{fahrenheit} F => {result1} C");
                    break;
            }
    }
    static void TaskSeven()
    {
        while (true) {
        Console.WriteLine("Enter range of nums. Num 1:");
        int num1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter range of nums. Num 2:");
        int num2 = int.Parse(Console.ReadLine());
        if (num1 >= num2) {
            Console.WriteLine("Error. Enter valid nums");
            break;
        }
            for (int i = num1; i < num2; i++)
            {
                if (i % 2 == 0) {
                    Console.WriteLine(i);
                    break;
                }
            }
                
      }
    }
    static void TaskEight()
    {
        bool ifArmstrong;
        Console.Write("Enter num: ");
        int num = int.Parse(Console.ReadLine());
        int num1 = num / 100;
        int num2 = (num / 10) % 10;
        int num3 = num % 10;
        if (num1 * num1 * num1 + num2 * num2 * num2 + num3 * num3 * num3 == num)
        {
            ifArmstrong = true;
        }
        else
        {
            ifArmstrong = false;
        }

        if (ifArmstrong == true) {
            Console.WriteLine($"The num {num} is an armstrong`s num!");
        }
        else {
            Console.WriteLine($"The num {num} isn`t an armstrong`s num!");
        }
    }
    static void TaskNine()
    {
        Console.Write("Enter num: ");
        int num = int.Parse(Console.ReadLine());
        int result = 0;
        for (int i = 1; i < num; i++)
        {
            if (num % i == 0) {
                result += i;
            }
        }
        if (result == num)
        {
            Console.WriteLine("The num is perfect!");
        }
        else
        {
            Console.WriteLine("The num isn`t perfect");
        }
    }
    static void Main()
    {
        while (true)
        {
            Console.Write("Choose task(1-9):  ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Please enter a valid number!");
                continue;
            }

            switch (choice)
            {
                case 1:
                    TaskOne();
                    break;
                case 2:
                    TaskTwo();
                    break;
                case 3:
                    TaskThree();
                    break;
                case 4:
                    TaskFour();
                    break;
                case 5:
                    TaskFive();
                    break;
                case 6:
                    TaskSix();
                    break;
                case 7:
                    TaskSeven();
                    break;
                case 8:
                    TaskEight();
                    break;
                case 9:
                    TaskNine();
                    break;
                case 0:
                    Console.WriteLine("Ty for using");
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }

    }
}