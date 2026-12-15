using System;

/*
=====================================================================
ОТВЕТЫ НА ВОПРОСЫ
=====================================================================

Вопрос 1. Что такое литерал? Приведи по одному литералу для double, string, char.
---------------------------------------------------------------------
Литерал — это фиксированное значение, записанное прямо в исходном коде
(константа, которая не вычисляется во время выполнения).
Примеры:
  double: 3.14
  string: "Привет"
  char:   'A'

Вопрос 2. Чем char отличается от string? Какие кавычки используются у каждого?
---------------------------------------------------------------------
char — это один символ (16-битный Unicode), записывается в одинарных
кавычках: 'A'. string — это последовательность символов (ссылочный тип),
записывается в двойных кавычках: "ABC". char — значимый тип (value type),
string — ссылочный (reference type).

Вопрос 3. Что делает var? Почему не компилируются var x; и var y = null;?
Можно ли после var n = 5; написать n = "text";?
---------------------------------------------------------------------
var — это не тип, а ключевое слово, которое просит компилятор вывести
тип переменной из инициализатора (неявная типизация). Тип фиксируется
на этапе компиляции.
  var x;      — ошибка: нет инициализатора, тип вывести невозможно.
  var y = null; — ошибка: null не имеет типа, тип вывести невозможно
                  (нужно явно указать, например string y = null;).
После var n = 5; переменная n имеет тип int. Написать n = "text";
нельзя — это ошибка компиляции, т.к. string не преобразуется в int.
var не делает переменную динамической.

Вопрос 4. Чем отличаются int.Parse, Convert.ToInt32 и int.TryParse?
Что произойдёт при вводе abc в каждом случае?
---------------------------------------------------------------------
int.Parse("abc")        — бросает исключение FormatException.
Convert.ToInt32("abc")  — тоже бросает исключение FormatException
                          (внутри вызывает Parse; для null возвращает 0).
int.TryParse("abc", out n) — не бросает исключение, возвращает false,
                          а в out-параметр записывает 0.
Т.е. Parse/Convert падают на "abc", а TryParse безопасно возвращает false.

Вопрос 5. Скомпилируется ли код и что выведется?
---------------------------------------------------------------------
a) string s = "A\tB\\C";
   Символы: 'A', табуляция, 'B', '\', 'C'. Длина = 5.
   Вывод: A<TAB>B\C
          5

b) string p = @"C:\temp\new";
   В verbatim-строке (@) обратный слэш не экранирует, строка буквальна.
   Длина = 12 (C : \ t e m p \ n e w).
   Вывод: C:\temp\new
          12

c) char c = 'A';
   Console.WriteLine(c + 1);        — char + int даёт int: 65 + 1 = 66.
   Console.WriteLine((char)(c + 1)); — приведение к char: 'B'.
   Вывод: 66
          B

d) int a = 7; int b = 2;
   Console.WriteLine(a / b);        — целочисленное деление: 3.
   double d = a / b;                — сначала целое деление (3), потом
                                      присваивается в double: 3.
   Console.WriteLine(d);            — 3 (как double, выведется "3").
   Console.WriteLine((double)a / b);— (double)7 / 2 = 3.5.
   Вывод: 3
          3
          3.5

Escape-последовательности:
---------------------------------------------------------------------
Одним Console.WriteLine без @:
  "Имя:\tОлег\nПуть: \"C:\\Users\\Admin\"\n\u00A9 2026"
  (\t — табуляция, \" — кавычка, \\ — обратный слэш,
   \u00A9 — Unicode-символ ©, \n — перевод строки).

=====================================================================
*/

namespace ConsoleApp1
{
    // 4.1. Статический класс MyMath
    public static class MyMath
    {
        // Возвращает квадрат числа
        public static int Square(int x)
        {
            return x * x;
        }

        // Возвращает большее из двух чисел
        public static int Max(int a, int b)
        {
            return a > b ? a : b;
        }

        // true, если число чётное
        public static bool IsEven(int n)
        {
            return n % 2 == 0;
        }

        // Печатает text, обрамлённый линиями ----- сверху и снизу
        public static void PrintLine(string text)
        {
            Console.WriteLine("-----");
            Console.WriteLine(text);
            Console.WriteLine("-----");
        }
    }

    // 4.2. Класс Lamp (по аналогии с Door)
    public class Lamp
    {
        // Поле без модификатора — закрыто для внешнего кода (private по умолчанию)
        bool IsOn = false;

        public void TurnOn()
        {
            IsOn = true;
        }

        public void TurnOff()
        {
            IsOn = false;
        }

        public string Status()
        {
            return IsOn ? "Включена" : "Выключена";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Part5_1();
            Part5_2();
            Part5_3();
            Part5_4();
            Part4_1();
            Part4_2();
            PartEscape();
        }

        // 5.1. Длина, первый, последний, сумма, минимум, максимум вручную
        static void Part5_1()
        {
            Console.WriteLine("=== 5.1 ===");
            int[] nums = { 5, 3, 9, 1, 7 };

            Console.WriteLine("Length: " + nums.Length);
            Console.WriteLine("Первый: " + nums[0]);
            Console.WriteLine("Последний: " + nums[nums.Length - 1]); // или nums[^1]

            int sum = 0;
            int min = nums[0];
            int max = nums[0];

            for (int i = 0; i < nums.Length; i++)
            {
                sum += nums[i];
                if (nums[i] < min) min = nums[i];
                if (nums[i] > max) max = nums[i];
            }

            Console.WriteLine("Сумма: " + sum);
            Console.WriteLine("Минимум: " + min);
            Console.WriteLine("Максимум: " + max);
        }

        // 5.2. Методы класса Array по порядку
        static void Part5_2()
        {
            Console.WriteLine("\n=== 5.2 ===");
            int[] nums = { 5, 3, 9, 1, 7 };

            // Array.Sort
            Array.Sort(nums);
            Console.WriteLine("Sort: " + string.Join(", ", nums));

            // Array.Reverse
            Array.Reverse(nums);
            Console.WriteLine("Reverse: " + string.Join(", ", nums));

            // Array.IndexOf
            int idx = Array.IndexOf(nums, 9);
            Console.WriteLine("IndexOf(9): " + idx);

            // Array.Copy(src, dst, n)
            int[] src = { 10, 20, 30, 40 };
            int[] dst = new int[4];
            Array.Copy(src, dst, 2);
            Console.WriteLine("Copy(src,dst,2): " + string.Join(", ", dst));

            // Array.Resize(ref nums, 8)
            Array.Resize(ref nums, 8);
            Console.WriteLine("Resize(8): " + string.Join(", ", nums));

            // Array.Clear(nums, 0, 2)
            Array.Clear(nums, 0, 2);
            Console.WriteLine("Clear(0,2): " + string.Join(", ", nums));
        }

        // 5.3. Предсказание: IndexOutOfRangeException
        static void Part5_3()
        {
            Console.WriteLine("\n=== 5.3 ===");
            int[] nums = { 5, 3, 9, 1, 7 };

            // Предсказание: nums.Length = 5, индексы 0..4.
            // nums[5] — выход за границы массива => IndexOutOfRangeException.
            // Код скомпилируется, но упадёт во время выполнения.
            try
            {
                Console.WriteLine(nums[nums.Length]);
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("Исключение: " + ex.GetType().Name);
            }
        }

        // 5.4. Ссылочная семантика массивов и независимая копия
        static void Part5_4()
        {
            Console.WriteLine("\n=== 5.4 ===");
            int[] nums = { 5, 3, 9, 1, 7 };

            int[] b = nums;   // b и nums ссылаются на один и тот же массив
            b[0] = 100;

            // nums[0] == 100, потому что это один и тот же объект в куче.
            Console.WriteLine("nums[0] после b[0]=100: " + nums[0]);

            // Два способа создать независимую копию:
            // 1) Array.Copy(nums, copy1, nums.Length);
            int[] copy1 = new int[nums.Length];
            Array.Copy(nums, copy1, nums.Length);

            // 2) nums.Clone() (или Enumerable.ToArray / new int[] + цикл)
            int[] copy2 = (int[])nums.Clone();

            // Проверка независимости
            copy1[0] = 777;
            copy2[0] = 888;
            Console.WriteLine("nums[0]: " + nums[0] + ", copy1[0]: " + copy1[0] + ", copy2[0]: " + copy2[0]);
        }

        // 4.1. Проверка методов MyMath
        static void Part4_1()
        {
            Console.WriteLine("\n=== 4.1 MyMath ===");
            Console.WriteLine("Square(5) = " + MyMath.Square(5));
            Console.WriteLine("Max(3, 7) = " + MyMath.Max(3, 7));
            Console.WriteLine("IsEven(4) = " + MyMath.IsEven(4));
            Console.WriteLine("IsEven(5) = " + MyMath.IsEven(5));
            MyMath.PrintLine("Привет из PrintLine");
        }

        // 4.2. Проверка класса Lamp
        static void Part4_2()
        {
            Console.WriteLine("\n=== 4.2 Lamp ===");
            Lamp lamp = new Lamp();
            Console.WriteLine("Начальный статус: " + lamp.Status());
            lamp.TurnOn();
            Console.WriteLine("После TurnOn: " + lamp.Status());
            lamp.TurnOff();
            Console.WriteLine("После TurnOff: " + lamp.Status());
        }

        // Escape-последовательности: вывод ровно заданного текста
        static void PartEscape()
        {
            Console.WriteLine("\n=== Escape ===");
            Console.WriteLine("Имя:\tОлег\nПуть: \"C:\\Users\\Admin\"\n\u00A9 2026");
        }
    }
}