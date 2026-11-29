using System;
using EmployeesApp.Models;

namespace EmployeesApp.Services
{
    // Сервис — это "мозг" приложения. Он проверяет данные перед тем, 
    // как отправить их в репозиторий (базу данных).
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repo;

        // ВАЖНО: мы зависим от ИНТЕРФЕЙСА, а не от конкретного класса.
        // Это позволяет нам в тестах подсунуть FakeEmployeeRepository (заглушку).
        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        // Найм сотрудника
        public int Hire(Employee e)
        {
            // Проверки бизнес-правил перед сохранением:
            if (e == null)
                throw new ArgumentNullException(nameof(e));
            if (string.IsNullOrWhiteSpace(e.FullName)) // IsNullOrWhiteSpace ловит и пустые строки, и строки из пробелов
                throw new ArgumentException("ФИО не может быть пустым", nameof(e));
            if (e.Salary < 0)
                throw new ArgumentException("Зарплата не может быть отрицательной", nameof(e));

            // Если все проверки пройдены — отправляем в репозиторий (в базу)
            return _repo.Add(e);
        }

        // Увольнение сотрудника
        public void Fire(int id)
        {
            // Сначала проверяем, существует ли такой сотрудник
            var e = _repo.GetById(id);
            if (e == null)
                throw new InvalidOperationException("Сотрудник не найден");

            // Если существует — удаляем
            _repo.Delete(id);
        }
    }
}