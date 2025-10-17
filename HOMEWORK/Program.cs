
using System; 
using MyApp;
using MyApp.Models;

class Program
{
    static void Main(string[] args)
    {
        // Задание 1
        
        Car car1 = new Car { Brand = "BMW", Model = "F90", Year = 2025, Mileage = 10000 };
        Car car2 = new Car { Brand = "ZEEKR", Model = "001", Year = 2025, Mileage = 3000 };
        car1.PrintInfo();
        car2.PrintInfo();

        // Задание 2
        
        User user = new User { Name = "Danil", Email = "sherbakov.99@mail.ru", IsActive = true };
        Console.WriteLine($"User: {user.Name}, Email: {user.Email}, Active: {user.IsActive}");

        // Задание 3
        
        ValueChecker checker = new ValueChecker();
        checker.CheckType(5);
        checker.CheckType("Hello");

        // Задание 4
      
        
//        System mySystem = new System();

//        Мы создали свой класс с названием System в нашем проекте, и теперь компилятор не может понять, какой именно System мы имеем в виду.

//Когда мы пишем просто System.Console.WriteLine, компилятор сначала ищет System в текущем пространстве имен, находит наш класс, а в нём нет свойства Console - вот и выдает ошибку.

//Чтобы явно указать, что мы хотим использовать именно встроенное пространство имен System из .NET, а не наш локальный класс, нужно писать global::System.Console.WriteLine.Префикс global::как бы говорит компилятору: "ищи в глобальном пространстве имен, игнорируя локальные объявления".

//Короче, это способ разрешить конфликт имен, когда наше локальное название перекрывает стандартное. Без global::компилятор думает, что мы обращаемся к нашему классу, а с global:: - понимает, что мы хотим именно системный System.

//         Правильно
//        global::System.Console.WriteLine("Hello from global::System.Console");

        // Задание 5
        
        Point position = new Point(10, 10);
        Rectangle rect = new Rectangle(20, 15, position);
        Console.WriteLine($"Прямоугольник: позиция ({rect.Position.X},{rect.Position.Y}), ширина {rect.Width}, высота {rect.Height}");
        Console.WriteLine($"Площадь: {rect.CalculateArea()}");
        Console.WriteLine($"Периметр: {rect.CalculatePerimeter()}");

        Point point1 = new Point(15, 15);
        Point point2 = new Point(5, 5);
        Point point3 = new Point(25, 20);

        Console.WriteLine($"Точка ({point1.X},{point1.Y}) внутри прямоугольника: {rect.ContainsPoint(point1)}");
        Console.WriteLine($"Точка ({point2.X},{point2.Y}) внутри прямоугольника: {rect.ContainsPoint(point2)}");
        Console.WriteLine($"Точка ({point3.X},{point3.Y}) внутри прямоугольника: {rect.ContainsPoint(point3)}");
    }
}