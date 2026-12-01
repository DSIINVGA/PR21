using System;
using System.Linq;

namespace StudentsApp
{
    public static class GradeCalculator
    {
        public static double CalculateAverage(int[] grades)
        {
            if (grades == null || grades.Length == 0)
                throw new ArgumentException("Список оценок не может быть пустым.", nameof(grades));

            foreach (int g in grades)
            {
                if (g < 2 || g > 5)
                    throw new ArgumentOutOfRangeException(nameof(grades), "Оценка должна быть в диапазоне от 2 до 5.");
            }

            return grades.Average();
        }

        public static string GetStatus(double average)
        {
            if (average < 2.0 || average > 5.0)
                throw new ArgumentOutOfRangeException(nameof(average), "Средний балл должен быть в диапазоне от 2 до 5.");

            if (average >= 4.75) return "Отличник";
            if (average >= 4.0) return "Хорошист";
            if (average >= 3.0) return "Успевающий";
            return "Неуспевающий";
        }

        public static int GetScholarshipPercent(double average)
        {
            if (average < 2 || average > 5)
                throw new ArgumentOutOfRangeException(nameof(average));
            if (average >= 5.0) return 50;
            if (average >= 4.5) return 25;
            return 0;
        }

        public static bool IsAtRisk(double average)
        {
            if (average < 2 || average > 5)
                throw new ArgumentOutOfRangeException(nameof(average));
            return average < 3.0;
        }
    }
}
