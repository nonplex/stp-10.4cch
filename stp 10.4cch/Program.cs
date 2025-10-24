using System;
using System.Globalization;

// по зд: Класс равнобедренный треугольник
public class RavnobedrenniyTreugolnik
{
    // по зд: Поля становятся protected (b)
    protected double osnovanie;  // длина основания
    protected double ugol;       // угол при вершине в градусах

    // по зд: Конструктор с параметрами (e)
    public RavnobedrenniyTreugolnik(double osnovanie, double ugol)
    {
        Init(osnovanie, ugol);
    }

    // по зд: Конструктор по умолчанию
    public RavnobedrenniyTreugolnik()
    {
        this.osnovanie = 0;
        this.ugol = 0;
    }

    // по зд: Свойство для доступа к основанию с проверкой
    public double Osnovanie
    {
        get { return osnovanie; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Основание должно быть положительным");
            osnovanie = value;
        }
    }

    // по зд: Метод инициализации всех полей
    public void Init(double osnovanie, double ugol)
    {
        // по зд: Защита от некорректных данных
        if (osnovanie <= 0)
            throw new ArgumentException("Основание должно быть положительным");

        if (ugol <= 0 || ugol >= 180)
            throw new ArgumentException("Угол должен быть в диапазоне (0, 180)");

        this.osnovanie = osnovanie;
        this.ugol = ugol;
    }

    // по зд: Ввод с клавиатуры всех полей
    public void Read()
    {
        double osn = 0, ugl = 0;
        bool validInput = false;

        // по зд: Цикл для ввода основания с проверкой
        while (!validInput)
        {
            try
            {
                Console.Write("Введите длину основания: ");
                osn = Convert.ToDouble(Console.ReadLine());
                if (osn <= 0)
                    throw new ArgumentException("Основание должно быть положительным");
                validInput = true;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите корректное число");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        validInput = false;

        // по зд: Цикл для ввода угла с проверкой
        while (!validInput)
        {
            try
            {
                Console.Write("Введите угол при вершине в градусах: ");
                ugl = Convert.ToDouble(Console.ReadLine());
                if (ugl <= 0 || ugl >= 180)
                    throw new ArgumentException("Угол должен быть в диапазоне (0, 180)");
                validInput = true;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите корректное число");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        Init(osn, ugl); // по зд: Используем Init для проверки корректности
    }

    // по зд: Вывод на экран всех полей
    public virtual void Display()
    {
        Console.WriteLine($"Основание: {osnovanie:F2}, Угол при вершине: {ugol:F2}°");
    }

    // по зд: Метод вычисления периметра
    public virtual double Perimeter()
    {
        // по зд: Вычисляем боковые стороны через основание и угол
        double radianUgol = Math.PI * ugol / 360; // угол между основанием и боковой стороной
        double bokovayaStorona = (osnovanie / 2) / Math.Cos(radianUgol);
        return osnovanie + 2 * bokovayaStorona;
    }

    // по зд: Геттер для угла
    public double GetUgol() { return ugol; }
}

// по зд: Производный класс треугольников на плоскости X0Y на расстоянии z
public class TriangleInPlane : RavnobedrenniyTreugolnik
{
    // по зд: Новое поле private (a)
    private double z;

    // по зд: Конструктор по умолчанию
    public TriangleInPlane() : base() // вызов конструктора базового класса
    {
        this.z = 0;
    }

    // по зд: Конструктор с параметрами (e) - вызов конструктора базового класса
    public TriangleInPlane(double osnovanie, double ugol, double z) : base(osnovanie, ugol)
    {
        this.z = z;
    }

    // по зд: Методы Get, Put для работы с полем z (a)
    public double GetZ()
    {
        return z;
    }

    public void SetZ(double z)
    {
        // по зд: Проверка корректности значения z
        if (z < 0)
            throw new ArgumentException("Расстояние z должно быть неотрицательным");
        this.z = z;
    }

    // по зд: Перегрузка метода perimeter с учетом нового поля (c)
    // базовый метод не вызывается, а доступ к полям базового класса обеспечивает модификатор protected
    public override double Perimeter()
    {
        // по зд: Вычисляем боковые стороны через основание и угол
        double radianUgol = Math.PI * this.ugol / 360; // угол между основанием и боковой стороной
        double bokovayaStorona = (this.osnovanie / 2) / Math.Cos(radianUgol);
        double basePerimeter = this.osnovanie + 2 * bokovayaStorona; // периметр треугольника на X0Y
        return basePerimeter + this.z; // "Периметр" такого треугольника – периметр треугольника на X0Y плюс z
    }

    // по зд: Перегрузка функции Init для производного класса с вызовом функции базового класса (d)
    public void Init(double osnovanie, double ugol, double z)
    {
        base.Init(osnovanie, ugol); // вызов функции базового класса
        this.z = z;
    }

    // по зд: Перегрузка функции Display для производного класса с вызовом функции базового класса (d)
    public override void Display()
    {
        base.Display(); // вызов функции базового класса
        Console.WriteLine($"Расстояние до плоскости z: {z:F2}");
    }

    // по зд: Оператор присваивания объекту производного класса объекта базового класса (f)
    public void Assign(RavnobedrenniyTreugolnik baseTriangle)
    {
        // по зд: Присваиваем поля базового класса
        this.osnovanie = baseTriangle.Osnovanie;
        this.ugol = baseTriangle.GetUgol();
        // по зд: При присваивании полю z присваивается длине отрезка x1,y1 x2,y2 объекта базового класса
        // В данном случае длина отрезка x1,y1 x2,y2 - это длина основания
        this.z = baseTriangle.Osnovanie;
    }

    // по зд: Перегруженный метод из задания 2.8.3 для шаблона
    public T ProcessWithTemplate<T>(T value)
    {
        // по зд: Метод возвращает переданный параметр без изменений, демонстрируя шаблон
        return value;
    }
}

// по зд: Внешние функции для обработки объектов
public static class TriangleFunctions
{
    // по зд: Функция сложения треугольников (сумма полей)
    public static RavnobedrenniyTreugolnik Add(RavnobedrenniyTreugolnik t1, RavnobedrenniyTreugolnik t2)
    {
        RavnobedrenniyTreugolnik result = new RavnobedrenniyTreugolnik();
        result.Init(t1.Osnovanie + t2.Osnovanie,
                   t1.GetUgol() + t2.GetUgol());
        return result;
    }
}

// по зд: Класс для демонстрации шаблона с производного класса
public class TemplateProcessor
{
    // по зд: Шаблонный метод для работы с перегруженным методом из производного класса
    public static void ProcessWithTemplate<T>(TriangleInPlane triangle, T value)
    {
        // по зд: Вызов перегруженного метода из производного класса с шаблонным параметром
        T result = triangle.ProcessWithTemplate(value);
        Console.WriteLine($"Шаблонный метод: передано {value}, получено {result}");
    }

    // по зд: Шаблонный метод для работы с базовым классом
    public static void ProcessWithTemplate<T>(RavnobedrenniyTreugolnik triangle, T value)
    {
        // по зд: Метод для базового класса (заглушка, т.к. в базовом классе нет такого метода)
        Console.WriteLine($"Шаблонный метод: базовый класс не имеет перегруженного метода, передано {value}");
    }
}

// по зд: Основной класс программы
class Program
{
    static void Main(string[] args)
    {
        // по зд: Установка русской локализации
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
        CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Демонстрация работы с равнобедренными треугольниками и шаблонами ===");

        // по зд: Ввод данных пользователем для базового класса
        Console.WriteLine("\n--- Ввод данных для базового треугольника ---");
        RavnobedrenniyTreugolnik baseTriangle = new RavnobedrenniyTreugolnik();
        baseTriangle.Read();
        baseTriangle.Display();
        Console.WriteLine($"Периметр: {baseTriangle.Perimeter():F2}");

        // по зд: Ввод данных пользователем для производного класса
        Console.WriteLine("\n--- Ввод данных для производного треугольника ---");
        TriangleInPlane derivedTriangle = new TriangleInPlane();
        derivedTriangle.Read();

        // по зд: Цикл для ввода z с проверкой
        bool validInput = false;
        while (!validInput)
        {
            try
            {
                Console.Write("Введите расстояние до плоскости z: ");
                double zInput = Convert.ToDouble(Console.ReadLine());
                derivedTriangle.SetZ(zInput);
                validInput = true;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите корректное число");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        derivedTriangle.Display();
        Console.WriteLine($"Периметр: {derivedTriangle.Perimeter():F2}");

        // по зд: Демонстрация использования шаблона для базового класса
        Console.WriteLine("\n--- Демонстрация шаблона для базового класса ---");

        // по зд: Ввод строки с проверкой
        string stringValue = GetValidStringInput("Введите строку для шаблона: ");
        TemplateProcessor.ProcessWithTemplate(baseTriangle, stringValue);

        // по зд: Ввод целого числа с проверкой
        int intValue = GetValidIntInput("Введите целое число для шаблона: ");
        TemplateProcessor.ProcessWithTemplate(baseTriangle, intValue);

        // по зд: Ввод вещественного числа с проверкой
        double doubleValue = GetValidDoubleInput("Введите вещественное число для шаблона: ");
        TemplateProcessor.ProcessWithTemplate(baseTriangle, doubleValue);

        // по зд: Демонстрация использования шаблона для производного класса
        Console.WriteLine("\n--- Демонстрация шаблона для производного класса ---");

        // по зд: Ввод строки с проверкой
        string derivedStringValue = GetValidStringInput("Введите строку для шаблона производного класса: ");
        TemplateProcessor.ProcessWithTemplate(derivedTriangle, derivedStringValue);

        // по зд: Ввод целого числа с проверкой
        int derivedIntValue = GetValidIntInput("Введите целое число для шаблона производного класса: ");
        TemplateProcessor.ProcessWithTemplate(derivedTriangle, derivedIntValue);

        // по зд: Ввод вещественного числа с проверкой
        double derivedDoubleValue = GetValidDoubleInput("Введите вещественное число для шаблона производного класса: ");
        TemplateProcessor.ProcessWithTemplate(derivedTriangle, derivedDoubleValue);

        // по зд: Дополнительная демонстрация работы методов
        Console.WriteLine("\n--- Дополнительная демонстрация ---");
        derivedTriangle.Display();
        Console.WriteLine($"Периметр: {derivedTriangle.Perimeter():F2}");

        // по зд: Проверка работы шаблонного метода напрямую
        Console.WriteLine("\n--- Прямой вызов шаблонного метода ---");

        // по зд: Ввод строки для прямого вызова
        string directValue = GetValidStringInput("Введите значение для прямого вызова шаблона: ");
        string result1 = derivedTriangle.ProcessWithTemplate(directValue);
        Console.WriteLine($"Результат прямого вызова: {result1}");

        // по зд: Ввод целого числа для прямого вызова
        int directIntValue = GetValidIntInput("Введите целое число для прямого вызова шаблона: ");
        int result2 = derivedTriangle.ProcessWithTemplate(directIntValue);
        Console.WriteLine($"Результат прямого вызова: {result2}");

        // по зд: Ввод вещественного числа для прямого вызова
        double directDoubleValue = GetValidDoubleInput("Введите вещественное число для прямого вызова шаблона: ");
        double result3 = derivedTriangle.ProcessWithTemplate(directDoubleValue);
        Console.WriteLine($"Результат прямого вызова: {result3:F2}");

        Console.ReadKey();
    }

    // по зд: Метод для получения корректной строки
    static string GetValidStringInput(string prompt)
    {
        string input;
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Ошибка: строка не может быть пустой");
            }
        } while (string.IsNullOrEmpty(input));
        return input;
    }

    // по зд: Метод для получения корректного целого числа
    static int GetValidIntInput(string prompt)
    {
        int result = 0; // по зд: Инициализация переменной
        bool validInput = false;

        while (!validInput)
        {
            try
            {
                Console.Write(prompt);
                result = Convert.ToInt32(Console.ReadLine());
                validInput = true;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите корректное целое число");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: число вне допустимого диапазона");
            }
        }

        return result;
    }

    // по зд: Метод для получения корректного вещественного числа
    static double GetValidDoubleInput(string prompt)
    {
        double result = 0.0; // по зд: Инициализация переменной
        bool validInput = false;

        while (!validInput)
        {
            try
            {
                Console.Write(prompt);
                result = Convert.ToDouble(Console.ReadLine());
                validInput = true;
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите корректное число");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: число вне допустимого диапазона");
            }
        }

        return result;
    }
}