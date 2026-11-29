using EmployeesApp.Models;

namespace EmployeesApp.Services
{
    // Интерфейс — это "контракт" или "правила игры". 
    // Он говорит: "Любой класс, который хочет работать с сотрудниками в базе, 
    // ОБЯЗАН иметь эти четыре метода".
    public interface IEmployeeRepository
    {
        int Add(Employee employee);    // Добавить сотрудника и вернуть его новый ID
        Employee GetById(int id);      // Найти сотрудника по ID
        bool Delete(int id);           // Удалить сотрудника по ID (вернуть true, если удалили)
        int Count();                   // Посчитать общее количество сотрудников
    }
}