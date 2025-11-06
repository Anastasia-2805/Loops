using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Парні числа від 2 до 20
            for (int i = 2; i <= 20; i += 2)
            {
                Console.WriteLine(i);
            }
        //Сума всіх чисел від 1 до 100
            int sum = 0;
            for (int i = 1; i <= 100; i++)
            {
                sum += i;
            }
            Console.WriteLine("Сума чисел від 1 до 100: " + sum);
        //Таблиця множиння від користувача
            Console.Write("Введіть число для таблиці множення: ");
            int number = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{number} x {i} = {number * i}");
            }
        //Факторіал числа від користувача
            Console.Write("Введіть число для обчислення факторіалу: ");
            int n = int.Parse(Console.ReadLine());
            long factorial = 1;
            for (int i = 1; i <= n; i++)
            {
                factorial *= i;
            }
            Console.WriteLine($"Факторіал числа {n} дорівнює {factorial}");
        //Сума простих чисел від 1 до 50
            int primeSum = 0;
            for (int i = 2; i <= 50; i++)
            {
                bool isPrime = true;
                for (int j = 2; j <= Math.Sqrt(i); j++)
                {
                    if (i % j == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                {
                    primeSum += i;
                }
            }
            Console.WriteLine("Сума простих чисел від 1 до 50: " + primeSum);
        //Програма двійкову систему числення
            Console.Write("Введіть десяткове число для конвертації в двійкову систему: ");
            int decimalNumber = int.Parse(Console.ReadLine());
            StringBuilder binary = new StringBuilder();
            while (decimalNumber > 0)
            {
                binary.Insert(0, decimalNumber % 2);
                decimalNumber /= 2;
            }
            Console.WriteLine("Двійкове представлення: " + binary.ToString());
        //Виведення чисел Фібоначчі до n-го числа
            Console.Write("Введіть кількість чисел Фібоначчі для виведення: ");
            int fibCount = int.Parse(Console.ReadLine());
            int a = 0, b = 1;
            Console.Write("Числа Фібоначчі: ");
            for (int i = 0; i < fibCount; i++)
            {
                Console.Write(a + " ");
                int temp = a;
                a = b;
                b = temp + b;
            }
        //Знайти найбільший спільний дільник (НСД) двох чисел
            Console.Write("\nВведіть перше число для обчислення НСД: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Введіть друге число для обчислення НСД: ");
            int num2 = int.Parse(Console.ReadLine());
            while (num2 != 0)
            {
                int temp = num2;
                num2 = num1 % num2;
                num1 = temp;
            }
            Console.WriteLine("Найбільший спільний дільник: " + num1);

        }
    }
}
