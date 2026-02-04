using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("СУММА ЧИСЕЛ, КОТОРЫЕ ДЕЛЯТСЯ НА 5 С ОСТАТКОМ 2 ИЛИ НА 3 С ОСТАТКОМ 1");

        bool repeat = true;

        while (repeat)
        {
            try
            {
                Console.Write("Сколько чисел проверить? ");
                int n = int.Parse(Console.ReadLine());

                if (n < 1)
                {
                    Console.WriteLine("Число должно быть больше 0");
                    continue;
                }

                Console.WriteLine("Числа от 1 до " + n + ":");

                // 1. Цикл for
                Console.WriteLine("1. Через цикл FOR:");
                int sumFor = 0;
                int countFor = 0;

                for (int i = 1; i <= n; i++)
                {
                    if ((i % 5 == 2) || (i % 3 == 1))
                    {
                        Console.Write(i + " ");
                        sumFor += i;
                        countFor++;
                    }
                }
                Console.WriteLine();
                Console.WriteLine("Сумма: " + sumFor + ", количество: " + countFor);

                // 2. Цикл while
                Console.WriteLine("2. Через цикл WHILE:");
                int sumWhile = 0;
                int countWhile = 0;
                int j = 1;

                while (j <= n)
                {
                    if ((j % 5 == 2) || (j % 3 == 1))
                    {
                        Console.Write(j + " ");
                        sumWhile += j;
                        countWhile++;
                    }
                    j++;
                }
                Console.WriteLine();
                Console.WriteLine("Сумма: " + sumWhile + ", количество: " + countWhile);

                // 3. Цикл do-while
                Console.WriteLine("3. Через цикл DO-WHILE:");
                int sumDoWhile = 0;
                int countDoWhile = 0;
                int k = 1;

                if (n >= 1)
                {
                    do
                    {
                        if ((k % 5 == 2) || (k % 3 == 1))
                        {
                            Console.Write(k + " ");
                            sumDoWhile += k;
                            countDoWhile++;
                        }
                        k++;
                    } while (k <= n);
                }
                Console.WriteLine();
                Console.WriteLine("Сумма: " + sumDoWhile + ", количество: " + countDoWhile);

                Console.Write("Еще раз? (да/нет): ");
                string answer = Console.ReadLine().ToLower();

                if (answer != "да" && answer != "д" && answer != "yes" && answer != "y")
                {
                    repeat = false;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите целое число");
            }
            catch (Exception)
            {
                Console.WriteLine("Произошла ошибка");
            }
        }

        Console.WriteLine("Конец программы");
        Console.ReadKey();
    }
}