using System;
using System.Globalization;

namespace ConsoleApp1
{
    internal class Program
    {

        static void Exercise1()

        {

            //Завдання 1
            //Користувач вводить із клавіатури число в діапазоні від 1 до 100.Якщо число кратне 3(ділиться на 3 без залишку) потрібно вивести слово Fizz. Якщо число кратне 5 потрібно вивести слово Buzz. Якщо число кратне 3 і 5 потрібно вивести Fizz Buzz. Якщо число не кратне не 3 і 5 потрібно вивести саме число.
            //Якщо користувач ввів значення не в діапазоні від 1 до 100 потрібно вивести повідомлення про помилку.

            Console.WriteLine("Write number from 1 to 100:");
            int number = int.Parse(Console.ReadLine());

            if (number < 1 || number > 100)
            {
                Console.WriteLine("ERROR: Number must be between 1 and 100.");
            }

            else if (number % 3 == 0 && number % 5 == 0)
            {
                Console.WriteLine("Fizz Buzz");
            }

            else if (number % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (number % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            else
            {
                Console.WriteLine(number);
            }
        }
        
        static void Exercise2()
        {
            //Завдання 2
            //Користувач вводить із клавіатури два числа. Перше число — це значення, друге число відсоток, який необхідно порахувати. Наприклад, ми ввели з клавіатури 90 і 10.Потрібно вивести на екран 10 відсотків від 90.Результат: 9.

            Console.WriteLine("Write number :");
            int number = int.Parse(Console.ReadLine());


            Console.WriteLine("Write persent :");
            int persent = int.Parse(Console.ReadLine());

            Console.WriteLine($"Result :{(number/100)*persent}");
        }

        static void Exercise3()
        {
            //Завдання 3
            //Користувач вводить із клавіатури чотири цифри. Необхідно створити число, що містить ці цифри. Наприклад, якщо з клавіатури введено 1, 5, 7, 8, тоді потрібно сформувати число 1578.
            string result = "";
            for(int i = 0; i < 4; i++)
            {
                Console.WriteLine("Write number");
                result += Console.ReadLine();
            }
            Console.WriteLine($"Result :{result}");
        }

        static void Exercise4()
        {
/*            Завдання 4
Користувач вводить шестизначне число. Після чого користувач вводить номери розрядів для обміну цифр.Наприклад, якщо користувач ввів один і шість -це означає, що треба обміняти місцями першу і шосту цифри.
Число 723895 має перетворитися на 523897.
Якщо користувач ввів не шестизначне число, потрібно вивести повідомлення про помилку.*/
            Console.WriteLine("Write a 6-digit number:");
            string number = Console.ReadLine();

            if (number.Length != 6 || !int.TryParse(number, out _))
            {
                Console.WriteLine("Error: Not a six-digit number!");
                return;
            }

            Console.Write("Enter first digit position (1–6): ");
            int index1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second digit position (1–6): ");
            int index2 = int.Parse(Console.ReadLine());


            char[] digits = number.ToCharArray();

            char temp = digits[index1 - 1];
            digits[index1 - 1] = digits[index2 - 1];
            digits[index2 - 1] = temp;

            string result = new string(digits);

            Console.WriteLine($"Result: {result}");
        }

//        Завдання 6
//Користувач вводить із клавіатури показання температури.Залежно від вибору користувача програма переводить температуру з Фаренгейта в Цельсій або навпаки.
        static void Exercise6()
        {
            Console.Write("Enter temperature value: ");
            if (!double.TryParse(Console.ReadLine(), out double temp))
            {
                Console.WriteLine("Invalid input!");
                return;
            }

            Console.WriteLine("Choose conversion:");
            Console.WriteLine("1 - Celsius to Fahrenheit");
            Console.WriteLine("2 - Fahrenheit to Celsius");
            Console.Write("Your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    double fahrenheit = temp * 9 / 5 + 32;
                    Console.WriteLine($"{temp}°C = {fahrenheit:F2}°F");
                    break;

                case "2":
                    double celsius = (temp - 32) * 5 / 9;
                    Console.WriteLine($"{temp}°F = {celsius:F2}°C");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
//        Завдання 5
//Користувач вводить із клавіатури дату.Додаток має відобразити назву сезону і дня тижня.Наприклад, якщо введено 22.12.2021, додаток має відобразити Winter Wednesday.
        static void Exrtcise5()
        {
            Console.Write("Enter a date (dd.MM.yyyy): ");
            string input = Console.ReadLine();

            if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                string dayOfWeek = date.DayOfWeek.ToString();


                string season = date.Month switch
                {
                    12 or 1 or 2 => "Winter",
                    3 or 4 or 5 => "Spring",
                    6 or 7 or 8 => "Summer",
                    9 or 10 or 11 => "Autumn",
                    _ => "Unknown"
                };


                if ((date.Month == 3 && date.Day >= 21) || (date.Month == 6 && date.Day >= 21) ||
                    (date.Month == 9 && date.Day >= 21) || (date.Month == 12 && date.Day >= 21))
                {
                    season = season switch
                    {
                        "Winter" => "Spring",
                        "Spring" => "Summer",
                        "Summer" => "Autumn",
                        "Autumn" => "Winter",
                        _ => season
                    };
                }

                Console.WriteLine($"{season} {dayOfWeek}");
            }
            else
            {
                Console.WriteLine("Invalid date format!");
            }
        }


        //Завдання 7
//Користувач вводить з клавіатури два числа.Потрібно показати всі парні числа у вказаному діапазоні.Якщо межі діапазону вказані неправильно, потрібно провести нормалізацію меж. Наприклад, користувач ввів 20 і 11, потрібна нормалізація, після якої початок діапазону стане дорівнювати 11, а кінець 20.
        static void Exercise7()
        {
            Console.Write("Enter first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int num2 = int.Parse(Console.ReadLine());

            int start = Math.Min(num1, num2);
            int end = Math.Max(num1, num2);

            Console.WriteLine($"Even numbers between {start} and {end}:");
            for (int i = start; i <= end; i++)
            {
                if (i % 2 == 0)
                    Console.Write(i + " ");
            }
            Console.WriteLine("\n");
        }

//        Завдання 8
//Користувач вводить число.Програма повинна визначити, чи є це число числом Армстронга(число Армстронга — це таке число, що дорівнює сумі своїх цифр, піднесених до степеня, що дорівнює кількості цих цифр). Наприклад, число 153 є числом Армстронга, оскільки 1^3 + 5^3 + 3^3 = 153.

        static void Exercise8()
        {
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());
            int original = num;
            int sum = 0;

            int digits = num.ToString().Length;

            while (num > 0)
            {
                int digit = num % 10;
                sum += (int)Math.Pow(digit, digits);
                num /= 10;
            }

            if (sum == original)
                Console.WriteLine($"{original} is an Armstrong number.\n");
            else
                Console.WriteLine($"{original} is NOT an Armstrong number.\n");
        }

        //Завдання 9
//Користувач вводить число.Програма повинна визначити, чи є це число досконалим.Досконале число — це число, яке дорівнює сумі всіх своїх дільників, крім самого себе(наприклад, 28 = 1 + 2 + 4 + 7 + 14).
        static void Exercise9()
        {
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());

            int sum = 0;
            for (int i = 1; i <= num / 2; i++)
            {
                if (num % i == 0)
                    sum += i;
            }

            if (sum == num)
                Console.WriteLine($"{num} is a perfect number.\n");
            else
                Console.WriteLine($"{num} is NOT a perfect number.\n");
        }


        static void Main(string[] args)
        {
            //Exercise1();
            //Exercise2();
            //Exercise3();
            //Exercise4();
            //Exrtcise5();
            //Exercise6(); 
            //Exercise7(); 
            //Exercise8(); 
            //Exercise9(); 




        }
    }
}
