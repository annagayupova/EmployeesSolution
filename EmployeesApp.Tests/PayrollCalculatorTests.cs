using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using EmployeesApp.Services;

namespace EmployeesApp.Tests
{
    // Атрибут [TestClass] говорит Visual Studio, что внутри этого класса есть тесты
    [TestClass]
    public class PayrollCalculatorTests
    {
        // Атрибут [TestMethod] помечает метод как тест. 
        // Имя теста построено по шаблону: Метод_Условие_ОжидаемыйРезультат
        [TestMethod]
        public void CalculateTax_Salary50000_Returns6500()
        {
            // Arrange (Подготовка)
            decimal salary = 50000m;

            // Act (Действие)
            decimal tax = PayrollCalculator.CalculateTax(salary);

            // Assert (Проверка)
            Assert.AreEqual(6500m, tax);
        }

        [TestMethod]
        public void CalculateTax_SalaryZero_ReturnsZero()
        {
            // Проверяем граничное значение: налог с нуля должен быть нулем
            Assert.AreEqual(0m, PayrollCalculator.CalculateTax(0m));
        }

        [TestMethod]
        public void CalculateTax_NegativeSalary_ThrowsArgumentException()
        {
            // Проверяем, что при некорректном вводе выбрасывается нужное исключение.
            // Assert.ThrowsException принимает лямбда-выражение (код, который должен упасть).
            Assert.ThrowsException<ArgumentException>(
                () => PayrollCalculator.CalculateTax(-1m));
        }

        [TestMethod]
        public void CalculateNetSalary_Salary50000_Returns43500()
        {
            // 50000 - 13% (6500) = 43500
            Assert.AreEqual(43500m, PayrollCalculator.CalculateNetSalary(50000m));
        }

        [TestMethod]
        public void GetExperienceYears_ExactlyOneYearAgo_ReturnsOne()
        {
            var today = new DateTime(2024, 06, 15);
            var hire = new DateTime(2023, 06, 15); // Ровно год назад

            // Должно вернуть ровно 1 (полный год прошел)
            Assert.AreEqual(1, PayrollCalculator.GetExperienceYears(hire, today));
        }

        [TestMethod]
        public void GetExperienceYears_OneDayShortOfYear_ReturnsZero()
        {
            var today = new DateTime(2024, 06, 15);
            var hire = new DateTime(2023, 06, 16); // На один день меньше года

            // Должно вернуть 0, так как полный год еще не прошел
            Assert.AreEqual(0, PayrollCalculator.GetExperienceYears(hire, today));
        }

        [TestMethod]
        public void GetExperienceYears_FutureHireDate_ThrowsArgumentException()
        {
            var today = new DateTime(2024, 06, 15);
            var hire = new DateTime(2025, 01, 01); // Дата в будущем

            Assert.ThrowsException<ArgumentException>(
                () => PayrollCalculator.GetExperienceYears(hire, today));
        }

        // [DataTestMethod] позволяет запустить один тест с разными наборами данных.
        // В тестах нельзя использовать decimal в DataRow, поэтому передаем double и приводим внутри.
        [DataTestMethod]
        [DataRow(0, 0.0)]      // Стаж 0 лет -> премия 0
        [DataRow(1, 5000.0)]   // Стаж 1 год -> 5% от 100000 = 5000
        [DataRow(5, 5000.0)]   // Стаж 5 лет (граница) -> 5% от 100000 = 5000
        [DataRow(6, 10000.0)]  // Стаж 6 лет -> 10% от 100000 = 10000
        public void CalculateBonus_VariousYears_ReturnsExpected(int years, double expected)
        {
            decimal salary = 100000m;
            decimal expectedBonus = (decimal)expected; // Приводим double к decimal

            decimal bonus = PayrollCalculator.CalculateBonus(salary, years);
            Assert.AreEqual(expectedBonus, bonus);
        }

        [DataTestMethod]
        [DataRow(10, 30)] // 10 лет - 30%
        [DataRow(6, 15)]  // 6 лет - 15%
        [DataRow(5, 15)]  // 5 лет (ГРАНИЧНОЕ ЗНАЧЕНИЕ) - ожидаем 15%. Тест упадет из-за дефекта!
        [DataRow(4, 0)]   // 4 года - 0%
        public void GetSeniorityBonusPercent_VariousYears_ReturnsExpected(int years, int expected)
        {
            // Act
            int actual = PayrollCalculator.GetSeniorityBonusPercent(years);

            // Assert
            Assert.AreEqual(expected, actual);
        }
    }
}