using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StudentsApp;

namespace StudentsApp.Tests
{
    [TestClass]
    public class GradeCalculatorTests
    {
        [DataTestMethod]
        [DataRow(new[] { 5, 5, 5 }, 5.0)]
        [DataRow(new[] { 4, 5, 3 }, 4.0)]
        [DataRow(new[] { 3, 3, 4, 4 }, 3.5)]
        public void CalculateAverage_ValidGrades_ReturnsExpectedAverage(int[] grades, double expected)
        {
            Assert.AreEqual(expected, GradeCalculator.CalculateAverage(grades), 0.001);
        }

        [TestMethod]
        public void CalculateAverage_NullGrades_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => GradeCalculator.CalculateAverage(null));
        }

        [TestMethod]
        public void CalculateAverage_EmptyGrades_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => GradeCalculator.CalculateAverage(new int[0]));
        }

        [TestMethod]
        public void CalculateAverage_GradeBelowTwo_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => GradeCalculator.CalculateAverage(new[] { 1, 4 }));
        }

        [TestMethod]
        public void CalculateAverage_GradeAboveFive_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => GradeCalculator.CalculateAverage(new[] { 5, 6 }));
        }

        [DataTestMethod]
        [DataRow(5.0, "Отличник")]
        [DataRow(4.5, "Хорошист")]
        [DataRow(3.5, "Успевающий")]
        [DataRow(2.5, "Неуспевающий")]
        public void GetStatus_VariousAverages_ReturnsExpectedStatus(double avg, string expected)
        {
            Assert.AreEqual(expected, GradeCalculator.GetStatus(avg));
        }

        [TestMethod]
        public void GetStatus_OutOfRange_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => GradeCalculator.GetStatus(1.5));
        }

        [DataTestMethod]
        [DataRow(5.0, 50)]
        [DataRow(4.8, 25)]
        [DataRow(4.5, 25)]   // граничное значение
        [DataRow(4.49, 0)]
        [DataRow(3.0, 0)]
        public void GetScholarshipPercent_VariousAverages_ReturnsExpectedPercent(double avg, int expected)
        {
            Assert.AreEqual(expected, GradeCalculator.GetScholarshipPercent(avg));
        }

        [TestMethod]
        public void GetScholarshipPercent_OutOfRange_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => GradeCalculator.GetScholarshipPercent(5.5));
        }

        [DataTestMethod]
        [DataRow(2.5, true)]
        [DataRow(3.0, false)]
        public void IsAtRisk_VariousAverages_ReturnsExpectedResult(double avg, bool expected)
        {
            Assert.AreEqual(expected, GradeCalculator.IsAtRisk(avg));
        }
    }
}
