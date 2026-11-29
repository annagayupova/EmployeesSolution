using System.Data.SqlClient;
using EmployeesApp.Models;

namespace EmployeesApp.Services
{
    // Настоящий репозиторий, который общается с реальной базой данных SQL Server.
    // Он реализует интерфейс IEmployeeRepository (двоеточие означает наследование).
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        // В конструктор передается строка подключения (она берется из App.config)
        public EmployeeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Добавление сотрудника в БД
        public int Add(Employee e)
        {
            // SQL-запрос. OUTPUT INSERTED.Id возвращает ID только что созданной записи.
            const string sql =
                "INSERT INTO Employees (FullName, Position, Salary, HireDate) " +
                "OUTPUT INSERTED.Id VALUES (@name, @pos, @salary, @hire)";

            // using гарантирует, что подключение к БД закроется, даже если произойдет ошибка.
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                // Используем параметры (@name и т.д.), чтобы защититься от SQL-инъекций!
                cmd.Parameters.AddWithValue("@name", e.FullName);
                cmd.Parameters.AddWithValue("@pos", e.Position);
                cmd.Parameters.AddWithValue("@salary", e.Salary);
                cmd.Parameters.AddWithValue("@hire", e.HireDate);

                con.Open(); // Открываем соединение
                return (int)cmd.ExecuteScalar(); // Выполняем запрос и приводим результат к int (возвращаем ID)
            }
        }

        // Получение сотрудника по ID
        public Employee GetById(int id)
        {
            const string sql =
                "SELECT Id, FullName, Position, Salary, HireDate FROM Employees WHERE Id = @id";

            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();

                // ExecuteReader используется для SELECT-запросов
                using (var r = cmd.ExecuteReader())
                {
                    // Если строк нет (r.Read() вернет false), возвращаем null
                    if (!r.Read()) return null;

                    // Если строка есть — собираем объект Employee из данных базы
                    return new Employee
                    {
                        Id = r.GetInt32(0),
                        FullName = r.GetString(1),
                        Position = r.GetString(2),
                        Salary = r.GetDecimal(3),
                        HireDate = r.GetDateTime(4)
                    };
                }
            }
        }

        // Удаление сотрудника
        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Employees WHERE Id = @id";

            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();

                // ExecuteNonQuery возвращает количество затронутых строк. 
                // Если больше 0 — значит, сотрудник был и его удалили (true).
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Подсчет количества сотрудников
        public int Count()
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Employees", con))
            {
                con.Open();
                // COUNT(*) возвращает одно число, поэтому ExecuteScalar идеально подходит
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}