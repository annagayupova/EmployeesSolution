using System;

namespace EmployeesApp.Services
{
    // Статический класс с бизнес-логикой.
    // Static означает, что нам не нужно создавать объект (new PayrollCalculator()), 
    // а можно вызывать методы напрямую: PayrollCalculator.CalculateTax(...)
    public static class PayrollCalculator
    {
        // Расчет налога (13%)
        public static decimal CalculateTax(decimal salary)
        {
            // Защитное программирование: если зарплата отрицательная, выбрасываем исключение.
            // Это защищает от некорректных данных.
            if (salary < 0)
                throw new ArgumentException("Зарплата не может быть отрицательной", nameof(salary));

            // Math.Round(..., 2, MidpointRounding.AwayFromZero) округляет до 2 знаков.
            // AwayFromZero — это стандартное математическое округление (0.5 округляется вверх).
            return Math.Round(salary * 0.13m, 2, MidpointRounding.AwayFromZero);
        }

        // Расчет зарплаты "на руки" (зарплата минус налог)
        public static decimal CalculateNetSalary(decimal salary)
        {
            if (salary < 0)
                throw new ArgumentException("Зарплата не может быть отрицательной", nameof(salary));

            // Вычитаем налог из зарплаты
            return Math.Round(salary - CalculateTax(salary), 2, MidpointRounding.AwayFromZero);
        }

        // Расчет стажа в полных годах
        public static int GetExperienceYears(DateTime hireDate, DateTime today)
        {
            // Если дата приема в будущем — это ошибка
            if (hireDate > today)
                throw new ArgumentException("Дата приёма не может быть позже текущей даты", nameof(hireDate));

            // Сначала вычитаем года
            int years = today.Year - hireDate.Year;

            // Затем проверяем: если текущий месяц меньше месяца приема, 
            // ИЛИ месяцы равны, но текущий день меньше дня приема, 
            // значит, "полный год" еще не прошел — отнимаем 1 год.
            if (today.Month < hireDate.Month || (today.Month == hireDate.Month && today.Day < hireDate.Day))
                years--;

            return years;
        }

        // Расчет премии в зависимости от стажа
        public static decimal CalculateBonus(decimal salary, int years)
        {
            if (salary < 0)
                throw new ArgumentException("Зарплата не может быть отрицательной", nameof(salary));
            if (years < 0)
                throw new ArgumentOutOfRangeException(nameof(years), "Стаж не может быть отрицательным");

            decimal percent; // Переменная для хранения процента премии

            // Меньше 1 года — 0%
            if (years < 1) percent = 0m;
            // От 1 до 5 лет включительно — 5%
            else if (years <= 5) percent = 5m;
            // Больше 5 лет — 10%
            else percent = 10m;

            // Считаем премию: зарплата * процент / 100
            return Math.Round(salary * percent / 100m, 2, MidpointRounding.AwayFromZero);
        }

        // Метод для расчета процента надбавки за выслугу лет
        public static int GetSeniorityBonusPercent(int years)
        {
            if (years < 0)
                throw new ArgumentOutOfRangeException(nameof(years));

            if (years >= 10) return 30; // от 10 лет - 30%

            // ВНИМАНИЕ: Здесь намеренно допущена ошибка (дефект).
            // Должно быть years >= 5 (от 5 до 9 лет - 15%).
            // Но написано years > 5, поэтому ровно за 5 лет будет 0%.
            if (years >= 5) return 15;

            return 0;
        }
    }
}