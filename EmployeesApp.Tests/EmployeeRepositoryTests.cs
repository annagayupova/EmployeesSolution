using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Transactions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using EmployeesApp.Models;
using EmployeesApp.Services;

namespace EmployeesApp.Tests
{
    [TestClass]
    public class EmployeeRepositoryTests
    {
        private TransactionScope _scope;
        private EmployeeRepository _repo;

        // [TestInitialize] выполняется перед каждым тестом
        [TestInitialize]
        public void Init()
        {
            // TransactionScope — это "магическая" штука. 
            // Она начинает транзакцию в базе данных. Все изменения, которые сделает тест, 
            // будут видны только внутри этой транзакции.
            _scope = new TransactionScope();

            // Читаем строку подключения из App.config
            string cs = ConfigurationManager.ConnectionStrings["EmployeesDb"].ConnectionString;
            _repo = new EmployeeRepository(cs);
        }

        // [TestCleanup] выполняется ПОСЛЕ каждого теста
        [TestCleanup]
        public void Cleanup()
        {
            // Мы НЕ вызываем _scope.Complete(). 
            // Из-за этого при вызове Dispose() все изменения в базе ОТКАТЫВАЮТСЯ (Rollback).
            // База остается в том же состоянии, что и до теста!
            _scope.Dispose();
        }

        private static Employee NewEmployee(decimal salary = 50000m)
        {
            return new Employee
            {
                FullName = "Иванов Иван Иванович",
                Position = "Инженер",
                Salary = salary,
                HireDate = new DateTime(2022, 03, 01)
            };
        }

        [TestMethod]
        public void AddAndGetById_ValidEmployee_ReturnsSameData()
        {
            // Arrange
            var emp = NewEmployee(75000m);

            // Act
            int id = _repo.Add(emp); // Добавляем в базу
            Employee loaded = _repo.GetById(id); // Читаем из базы

            // Assert (проверяем, что данные не исказились)
            Assert.IsTrue(id > 0);
            Assert.IsNotNull(loaded);
            Assert.AreEqual("Иванов Иван Иванович", loaded.FullName);
            Assert.AreEqual("Инженер", loaded.Position);
            Assert.AreEqual(75000m, loaded.Salary);
            Assert.AreEqual(new DateTime(2022, 03, 01), loaded.HireDate);
        }

        [TestMethod]
        public void GetById_NotExistingId_ReturnsNull()
        {
            // Ищем ID -1, которого не существует
            Assert.IsNull(_repo.GetById(-1));
        }

        [TestMethod]
        public void Delete_ExistingEmployee_GetByIdReturnsNull()
        {
            int id = _repo.Add(NewEmployee()); // Добавили
            bool deleted = _repo.Delete(id);   // Удалили

            Assert.IsTrue(deleted);
            Assert.IsNull(_repo.GetById(id));  // Проверяем, что больше нет
        }

        [TestMethod]
        public void Add_ValidEmployee_IncreasesCountByOne()
        {
            int before = _repo.Count(); // Считаем до
            _repo.Add(NewEmployee());   // Добавляем
            Assert.AreEqual(before + 1, _repo.Count()); // Считаем после
        }

        [TestMethod]
        public void Add_NegativeSalary_ThrowsSqlException()
        {
            // В таблице Employees есть ограничение CHECK (Salary >= 0).
            // Если мы попытаемся вставить -1, база данных выдаст ошибку SqlException.
            // Этот тест доказывает, что ограничение в базе работает.
            Assert.ThrowsException<SqlException>(() => _repo.Add(NewEmployee(-1m)));
        }
    }
}