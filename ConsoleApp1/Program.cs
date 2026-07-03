using System;

namespace QuadraticEquationSolver
{
    // Класс, хранящий коэффициенты уравнения
    class Equation
    {
        public double A { get; }
        public double B { get; }
        public double C { get; }

        public Equation(double a, double b, double c)
        {
            A = a;
            B = b;
            C = c;
        }
    }

    // Класс, хранящий результат решения
    class Solution
    {
        // Количество корней: 0, 1 или 2
        public int RootsCount { get; }
        // Первый корень (или единственный)
        public double? Root1 { get; }
        // Второй корень
        public double? Root2 { get; }

        public Solution(int rootsCount, double? root1 = null, double? root2 = null)
        {
            RootsCount = rootsCount;
            Root1 = root1;
            Root2 = root2;
        }
    }

    // Класс, содержащий логику решения
    class Solver
    {
        // Публичный метод для решения уравнения
        public Solution Solve(Equation equation)
        {
            double a = equation.A;
            double b = equation.B;
            double c = equation.C;

            // Вычисляем дискриминант
            double discriminant = b * b - 4 * a * c;

            // Нет корней
            if (discriminant < 0)
            {
                return new Solution(0);
            }
            // Один корень
            else if (discriminant == 0)
            {
                double root = -b / (2 * a);
                return new Solution(1, root);
            }
            // Два корня
            else
            {
                double sqrtD = Math.Sqrt(discriminant);
                double root1 = (-b + sqrtD) / (2 * a);
                double root2 = (-b - sqrtD) / (2 * a);
                return new Solution(2, root1, root2);
            }
        }
    }

    // Основная программа (класс Program)
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Решение квадратного уравнения ax^2 + bx + c = 0 ===");

            // Ввод коэффициентов
            Console.Write("Введите коэффициент a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Введите коэффициент b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Введите коэффициент c: ");
            double c = double.Parse(Console.ReadLine());

            // Создаем объекты
            Equation equation = new Equation(a, b, c);
            Solver solver = new Solver();
            Solution solution = solver.Solve(equation);

            // Вывод результата
            Console.WriteLine("\nРезультат:");
            switch (solution.RootsCount)
            {
                case 0:
                    Console.WriteLine("Действительных корней нет.");
                    break;
                case 1:
                    Console.WriteLine($"Один корень: x = {solution.Root1}");
                    break;
                case 2:
                    Console.WriteLine($"Два корня: x1 = {solution.Root1}, x2 = {solution.Root2}");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}