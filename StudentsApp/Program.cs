using System;

namespace StudentsApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("StudentsApp — Практическая работа № 21 (Тестовый пример)");
            double avg = GradeCalculator.CalculateAverage(new[] { 5, 4, 5, 4 });
            Console.WriteLine($"Средний балл: {avg:F2}, статус: {GradeCalculator.GetStatus(avg)}");
        }
    }
}
