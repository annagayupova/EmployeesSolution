using System;

namespace EmployeesApp.Models
{
    // Класс-модель, описывающий сущность "Сотрудник".
    // Он просто хранит данные и не содержит никакой логики.
    public class Employee
    {
        public int Id { get; set; }                  // Уникальный идентификатор (генерируется базой)
        public string FullName { get; set; }         // ФИО сотрудника
        public string Position { get; set; }         // Должность
        public decimal Salary { get; set; }          // Зарплата (decimal используется для денег, чтобы не терять копейки)
        public DateTime HireDate { get; set; }       // Дата приема на работу
    }
}