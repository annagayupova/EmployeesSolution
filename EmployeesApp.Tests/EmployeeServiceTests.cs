using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using EmployeesApp.Models;
using EmployeesApp.Services;

namespace EmployeesApp.Tests
{
    // Заглушка (Fake). Она реализует тот же интерфейс, что и настоящий репозиторий,
    // но хранит данные не в базе, а в обычном списке (List) в оперативной памяти.
    public class FakeEmployeeRepository : IEmployeeRepository
    {
        private readonly List<Employee> _items = new List<Employee>();

        public int Add(Employee e)
        {
            e.Id = _items.Count + 1; // Имитируем IDENTITY из базы данных
            _items.Add(e);
            return e.Id;
        }

        public Employee GetById(int id)
        {
            // LINQ-запрос: найти первого сотрудника с нужным ID или вернуть null
            return _items.FirstOrDefault(x => x.Id == id);
        }

        public bool Delete(int id)
        {
            var e = GetById(id);
            if (e == null) return false;
            _items.Remove(e);
            return true;
        }

        public int Count() => _items.Count; // Лямбда-выражение для краткости
    }

    [TestClass]
    public class EmployeeServiceTests
    {
        private FakeEmployeeRepository _fake;
        private EmployeeService _service;

        // [TestInitialize] запускается ПЕРЕД КАЖДЫМ тестом в этом классе.
        // Это гарантирует, что каждый тест начинает работу с "чистого листа" (пустого списка).
        [TestInitialize]
        public void Init()
        {
            _fake = new FakeEmployeeRepository();
            _service = new EmployeeService(_fake); // Передаем заглушку вместо реальной базы
        }

        // Вспомогательный метод, чтобы не писать создание объекта в каждом тесте
        private static Employee NewEmployee(string name = "Петров Пётр", decimal salary = 50000m)
        {
            return new Employee
            {
                FullName = name,
                Position = "Бухгалтер",
                Salary = salary,
                HireDate = new DateTime(2023, 01, 15)
            };
        }

        [TestMethod]
        public void Hire_ValidEmployee_SavedInRepository()
        {
            var e = NewEmployee();
            int id = _service.Hire(e);

            // Проверяем, что в заглушке теперь 1 сотрудник, и его можно найти по ID
            Assert.AreEqual(1, _fake.Count());
            Assert.IsNotNull(_fake.GetById(id));
        }

        [TestMethod]
        public void Hire_EmptyFullName_ThrowsArgumentException()
        {
            // Передаем строку из пробелов. Метод Hire должен отреагировать исключением.
            var e = NewEmployee(name: "   ");
            Assert.ThrowsException<ArgumentException>(() => _service.Hire(e));
        }

        [TestMethod]
        public void Hire_NegativeSalary_ThrowsArgumentException()
        {
            var e = NewEmployee(salary: -100m);
            Assert.ThrowsException<ArgumentException>(() => _service.Hire(e));
        }

        [TestMethod]
        public void Fire_NotExistingEmployee_ThrowsInvalidOperationException()
        {
            // Пытаемся уволить сотрудника с ID 999, которого нет
            Assert.ThrowsException<InvalidOperationException>(() => _service.Fire(999));
        }

        [TestMethod]
        public void Fire_ExistingEmployee_RemovedFromRepository()
        {
            int id = _service.Hire(NewEmployee()); // Сначала нанимаем
            _service.Fire(id);                     // Потом увольняем

            // Проверяем, что список пуст и сотрудник больше не находится
            Assert.AreEqual(0, _fake.Count());
            Assert.IsNull(_fake.GetById(id));
        }

        [TestMethod]
        public void Hire_Null_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _service.Hire(null));
        }
    }
}