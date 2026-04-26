using System;

namespace PositiveRealNumberApp
{
    class PositiveRealNumber
    {
        // Закрытые поля
        private int integerPart;
        private double fractionalPart;

        // Конструктор по умолчанию
        public PositiveRealNumber()
        {
            this.integerPart = 0;
            this.fractionalPart = 0.0;
        }

        // Конструктор с параметрами
        public PositiveRealNumber(int integerPart, double fractionalPart)
        {
            Init(integerPart, fractionalPart);
        }

        // Метод инициализации всех полей
        public void Init(int integerPart, double fractionalPart)
        {
            if (integerPart < 0 || fractionalPart < 0 || fractionalPart >= 1)
            {
                throw new ArgumentException("Целая часть должна быть >= 0, дробная часть: 0 <= fractionalPart < 1");
            }
            this.integerPart = integerPart;
            this.fractionalPart = fractionalPart;
            Normalize();
        }

        // Ввод с клавиатуры всех полей
        public void Read()
        {
            // Ввод целой части
            while (true)
            {
                Console.Write("Введите целую часть (>= 0): ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int intPart) && intPart >= 0)
                {
                    this.integerPart = intPart;
                    break;
                }
                else
                {
                    Console.WriteLine("Ошибка: целая часть должна быть целым числом >= 0");
                }
            }

            // Ввод дробной части
            while (true)
            {
                Console.Write("Введите дробную часть (0 <= дробь < 1): ");
                string input = Console.ReadLine();
                if (double.TryParse(input, out double fracPart) && fracPart >= 0 && fracPart < 1)
                {
                    this.fractionalPart = fracPart;
                    break;
                }
                else
                {
                    Console.WriteLine("Ошибка: дробная часть должна быть числом в диапазоне [0, 1)");
                }
            }

            Normalize();
        }

        // Вывод на экран всех полей
        public void Display()
        {
            double fullNumber = integerPart + fractionalPart;
            Console.WriteLine($"({integerPart} {fractionalPart:F1}) = {fullNumber:F3}");
        }

        // Свойство (property) для доступа к полному числу
        public double FullNumber
        {
            get { return integerPart + fractionalPart; }
        }

        // Свойство для доступа к целой части
        public int IntegerPart
        {
            get { return integerPart; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Целая часть должна быть >= 0");
                integerPart = value;
                Normalize();
            }
        }

        // Свойство для доступа к дробной части
        public double FractionalPart
        {
            get { return fractionalPart; }
            set
            {
                if (value < 0 || value >= 1)
                    throw new ArgumentException("Дробная часть должна быть: 0 <= fractionalPart < 1");
                fractionalPart = value;
                Normalize();
            }
        }

        // ПЕРВАЯ ФУНКЦИЯ: округление числа до ближайшего целого
        public int RoundToNearestInteger()
        {
            return (int)Math.Round(FullNumber);
        }

        // ВТОРАЯ ФУНКЦИЯ: сложение двух чисел данного класса
        public static PositiveRealNumber Add(PositiveRealNumber num1, PositiveRealNumber num2)
        {
            // Складываем оба числа как вещественные
            double sum = num1.FullNumber + num2.FullNumber;

            // Разделяем результат на целую и дробную части
            int resultIntegerPart = (int)sum;
            double resultFractionalPart = sum - resultIntegerPart;

            // Создаем и возвращаем новый объект
            return new PositiveRealNumber(resultIntegerPart, resultFractionalPart);
        }

        // Вспомогательный метод для нормализации числа
        private void Normalize()
        {
            if (fractionalPart >= 1.0)
            {
                int extraInteger = (int)fractionalPart;
                integerPart += extraInteger;
                fractionalPart -= extraInteger;
            }

            // Округляем дробную часть до 3 знаков для избежания ошибок точности
            fractionalPart = Math.Round(fractionalPart, 3);

            // Если из-за округления fractionalPart стал равен 1, корректируем
            if (fractionalPart >= 1.0)
            {
                integerPart += 1;
                fractionalPart = 0.0;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== РАБОТА С ПОЛОЖИТЕЛЬНЫМИ ВЕЩЕСТВЕННЫМИ ЧИСЛАМИ ===\n");

            // Создаем два объекта числа
            PositiveRealNumber num1 = new PositiveRealNumber();
            PositiveRealNumber num2 = new PositiveRealNumber();

            // Ввод данных
            Console.WriteLine("=== Ввод первого числа ===");
            num1.Read();

            Console.WriteLine("\n=== Ввод второго числа ===");
            num2.Read();

            // Вывод введенных чисел
            Console.WriteLine("\n=== Введенные числа ===");
            Console.Write("Число 1: ");
            num1.Display();
            Console.Write("Число 2: ");
            num2.Display();

            // Демонстрация свойства (property)
            Console.WriteLine("\n=== Использование свойства FullNumber ===");
            Console.WriteLine($"Полное число 1: {num1.FullNumber:F3}");
            Console.WriteLine($"Полное число 2: {num2.FullNumber:F3}");

            // Демонстрация округления
            Console.WriteLine("\n=== Округление чисел ===");
            int rounded1 = num1.RoundToNearestInteger();
            int rounded2 = num2.RoundToNearestInteger();
            Console.WriteLine($"Округление числа 1: {rounded1}");
            Console.WriteLine($"Округление числа 2: {rounded2}");

            // Демонстрация сложения
            Console.WriteLine("\n=== Сложение чисел ===");
            PositiveRealNumber sum = PositiveRealNumber.Add(num1, num2);
            Console.Write("Результат сложения: ");
            sum.Display();

            // Демонстрация примера из задания
            Console.WriteLine("\n=== Пример из задания: (3 0,7) + (4 0,4) = (8 0,1) ===");
            PositiveRealNumber example1 = new PositiveRealNumber(3, 0.7);
            PositiveRealNumber example2 = new PositiveRealNumber(4, 0.4);

            Console.Write("Пример 1: ");
            example1.Display();
            Console.Write("Пример 2: ");
            example2.Display();

            PositiveRealNumber exampleSum = PositiveRealNumber.Add(example1, example2);
            Console.Write("Сумма примеров: ");
            exampleSum.Display();

            Console.WriteLine($"Округление примера 1: {example1.RoundToNearestInteger()}");
            Console.WriteLine($"Округление примера 2: {example2.RoundToNearestInteger()}");

            // Демонстрация работы свойств
            Console.WriteLine("\n=== Демонстрация работы свойств ===");
            try
            {
                PositiveRealNumber testNumber = new PositiveRealNumber();
                testNumber.IntegerPart = 5;
                testNumber.FractionalPart = 0.333;
                Console.Write("Тестовое число через свойства: ");
                testNumber.Display();
                Console.WriteLine($"Полное число через свойство: {testNumber.FullNumber:F3}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            // Тестирование граничных случаев
            Console.WriteLine("\n=== Тестирование граничных случаев ===");
            TestBoundaryCases();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void TestBoundaryCases()
        {
            try
            {
                // Тест с числами, где дробная часть близка к 1
                PositiveRealNumber num3 = new PositiveRealNumber(2, 0.999);
                PositiveRealNumber num4 = new PositiveRealNumber(1, 0.001);

                Console.Write("Граничный тест 1: ");
                num3.Display();
                Console.Write("Граничный тест 2: ");
                num4.Display();

                PositiveRealNumber sum = PositiveRealNumber.Add(num3, num4);
                Console.Write("Сумма граничных тестов: ");
                sum.Display();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в граничных тестах: {ex.Message}");
            }
        }
    }
}