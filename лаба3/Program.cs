using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
class Program
{
    static void Main(string[] args)
    {
        bool working = true;
        while (working)
        {
            Console.WriteLine("---Меню Действия---");
            Console.WriteLine("1) Отгадайте ответ");
            Console.WriteLine("2) ФИО и номер группы");
            Console.WriteLine("3) Сортировка-массива");
            Console.WriteLine("4) Выход");
            Console.Write("Введите номер выбранной строки: ");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                Game();
            }
            if (choice == "2")
            {
                User();
            }
            if (choice == "3")
            {
                Array();
            }
            if (choice == "4")
            {

                if (Exit())
                {
                    working = false;
                }
            }
        }
    }

    static double ReadDouble(string message)
    {
        double value;
        while (true)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine(), out value))
            {
                return value;
            }
            Console.WriteLine("Ошибка! Нужно ввести число цифрами.");
        }
    }

    static void User()
    {
        Console.Clear();
        Console.WriteLine("---ФИО ПОЛЬЗОВАТЕЛЯ---\n");
        Console.WriteLine("Наседкин Дмитрий Сергеевич, номер группы 6103-09.03.01\n");
    }

    static int[] ArrayClone(int[] array)
    {
        return (int[])array.Clone();
    }

    static int ArrayZero()
    {
        double MyArray;
        while (true)
        {
            MyArray = ReadDouble("");
            if (MyArray > 0 && MyArray % 1 == 0)
            {
                return (int)MyArray;
            }
            Console.WriteLine("Введите число,которое больше 0!");
        }
    }

    static int[] ArrayLength(int MyArray)
    {
        int[] array = new int[MyArray];
        for (int i = 0; i < array.Length; i++)
        {

            array[i] = Random.Shared.Next(-1000, 1000);

        }
        return array;
    }

    static void PrintArray(int[] array)
    {

        if (array.Length > 10)
        {
            Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10.");
        }
        else
        {
            Console.WriteLine(string.Join(", ", array));
        }
    }

    static int[] GnomSort(int[] Array)
    {
        int[] GnomArray = ArrayClone(Array);
        int temp;
        int index = 1;
        while (index < GnomArray.Length)
        {
            if (GnomArray[index - 1] <= GnomArray[index])
            {
                index++;
            }
            else
            {
                temp = GnomArray[index - 1];
                GnomArray[index - 1] = GnomArray[index];
                GnomArray[index] = temp;
                index--;
                if (index == 0)
                {
                    index++;
                }
            }
        }
        return GnomArray;
    }

    static int[] MixSort(int[] Array)
    {
        int temp;
        int[] MixArray = ArrayClone(Array);
        int left = 0;
        int right = MixArray.Length - 1;

        while (left < right)
        {
            for (int i = left; i < right; i++)
            {
                if (MixArray[i] > MixArray[i + 1])
                {
                    temp = MixArray[i];
                    MixArray[i] = MixArray[i + 1];
                    MixArray[i + 1] = temp;
                }
            }
            right--;

            for (int i = right; i > left; i--)
            {
                if (MixArray[i - 1] > MixArray[i])
                {
                    temp = MixArray[i - 1];
                    MixArray[i - 1] = MixArray[i];
                    MixArray[i] = temp;
                }
            }
            left++;
        }
        return MixArray;
    }

    static void Array()
    {
        Console.Clear();
        Console.WriteLine("Введите размер массива: ");
        int MyArray = ArrayZero();
        int[] array = ArrayLength(MyArray);
        Console.WriteLine("Элементы в массиве: ");
        PrintArray(array);
        Stopwatch sw = new Stopwatch();
        sw.Start();
        int[] GnomArray1 = GnomSort(array);
        sw.Stop();
        long GT = sw.ElapsedTicks;
        sw.Reset();
        sw.Start();
        int[] MixArray1 = MixSort(array);
        sw.Stop();
        long MT = sw.ElapsedTicks;
        Console.WriteLine("Результат шейкерной сортировки");
        PrintArray(MixArray1);
        Console.WriteLine("Результат гномьей сортировки");
        PrintArray(GnomArray1);
        Console.WriteLine($"Гномья сортировка: {GT} тиков");
        Console.WriteLine($"Шейкерная сортировка: {MT} тиков");
        if (GT > MT)
        {
            Console.WriteLine("Шейкерная сортировка быстрее");

        }
        else if (GT < MT)
        {
            Console.WriteLine("гномья сортировка быстрее");
        }
        else
        {
            Console.WriteLine("Время выполнения сортировок одинаковы");
        }
    }
    static bool Exit()
    {
        Console.Clear();
        Console.WriteLine("---ВЫХОД---");
        Console.WriteLine("Вы точно хотите выйти?");
        Console.WriteLine("Д - да| Н - нет");
        string exit = Console.ReadLine();
        if (exit == "Д")
        {
            return true;
        }
        else if (exit == "Н")
        {
            Console.WriteLine("Остаемся тут");
            return false;
        }
        else
        {
            Console.WriteLine("Ошибка! Введенно неверное значение");
            return false;
        }
    }

    static void Game()
    {
        Console.Clear();
        Console.WriteLine("---ОТГАДАЙТЕ ОТВЕТ---");
        double a1 = 0, b1 = 0;
        bool firstNUM = false, secondNUM = false;
        a1 = ReadDouble("Введите 1 число");

        while (!secondNUM)
        {
            b1 = ReadDouble("Введите 2 число: ");

            if (Math.Cos(b1) < 0)
            {
                Console.WriteLine("При таком 'b' косинус отрицательный, введите другое число");
            }
            else
            {
                secondNUM = true;
            }
        }
        double res = GameFunction(a1, b1);
        GameAnswer(res);
    }

    static double GameFunction(double a1, double b1)
    {
        double f = Math.Pow(Math.Sin((3 * Math.PI / 4) + (a1 / 3)), 2) + Math.Sqrt(Math.Cos(b1));
        return Math.Round(f, 2);
    }

    static void GameAnswer(double res)
    {
        int TRY = 3;
        bool win = false;
        while (TRY > 0 && !win)
        {

            double answer = ReadDouble($"Каков результат f? (Попыток осталось: {TRY}): "); ;
            if (Math.Round(answer, 2) == res)
            {
                Console.WriteLine("Ответ верный! Вы выиграли!");

                win = true;
            }
            else
            {
                Console.WriteLine("Ответ неверный.");
                TRY--;
            }
        }
        if (!win)
        {
            Console.WriteLine($"\nВы проиграли! Правильный ответ был: {res}");
        }
    }
}