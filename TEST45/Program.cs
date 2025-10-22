using Microsoft.EntityFrameworkCore;
using TEST45.Models;

namespace TEST45
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new ApplicationContext();
            try
            {
                context.Database.ExecuteSqlRaw("SELECT 1");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка соединения с базой данных: {ex.Message}");
            }
            while (true)
            {
                Console.WriteLine("Команды:");
                Console.WriteLine("1 - Добавить нового сотрудника");
                Console.WriteLine("2 - Посмотреть всех сотрудников");
                Console.WriteLine("3 - Обновить информацию о сотруднике");
                Console.WriteLine("4 - Удалить сотрудника");
                Console.WriteLine("5 - Кол-во сотрудников с зарплатой выше средней");
                Console.WriteLine("0 - Выйти");
                var comand = Console.ReadLine();

                switch (comand)
                {
                    case "1":
                        AddEmployee(context);
                        break;
                    case "2":
                        ListEmployees(context);
                        break;
                    case "3":
                        UpdateEmployee(context);
                        break;
                    case "4":
                        DeleteEmployee(context);
                        break;
                    case "5":
                        CountAboveAverageSalary(context);
                        break;
                    case "0":
                        context.Dispose();
                        return;
                    default:
                        break;
                }
            }
        }

        static void AddEmployee(ApplicationContext context)
        {
            Console.Write("Имя: ");
            var firstName = Console.ReadLine();
            Console.Write("Фамилия: ");
            var lastName = Console.ReadLine();
            Console.Write("Зарплата: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal salary))
            {
                Console.WriteLine("Некорректный воод!");
                return;
            }

            context.Employees.Add(new Employee { FirstName = firstName, LastName = lastName, Salary = salary });
            context.SaveChanges();
            Console.WriteLine("Сотрудник добавлен.");
        }

        static void ListEmployees(ApplicationContext context)
        {
            var employees = context.Employees.ToList();
            if (!employees.Any())
            {
                Console.WriteLine("Сотрудники не найдены.");
                return;
            }

            Console.WriteLine("\nСписок сотрудников:");
            foreach (var e in employees)
            {
                Console.WriteLine($"Id: {e.EmployeeID}, Имя: {e.FirstName}, Фамилия: {e.LastName}, Зарплата: {e.Salary}");
            }
        }

        static void UpdateEmployee(ApplicationContext context)
        {
            Console.Write("Введите Id сотрудника для обновления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Некорректный ввод!.");
                return;
            }

            var employee = context.Employees.Find(id);
            if (employee == null)
            {
                Console.WriteLine($"Сотрудник с id {0} не найден.", id);
                return;
            }
            Console.WriteLine("Если не желаете изменять старое значение поля, то оставьте его пустым!");
            Console.Write($"Новое имя (текущее {employee.FirstName}): ");
            var firstName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(firstName))
                employee.FirstName = firstName;

            Console.Write($"Новая фамилия (текущая {employee.LastName}): ");
            var lastName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(lastName))
                employee.LastName = lastName;

            Console.Write($"Новая зарплата (текущая {employee.Salary}): ");
            var salaryInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(salaryInput) && decimal.TryParse(salaryInput, out decimal salary))
                employee.Salary = salary;

            context.SaveChanges();
            Console.WriteLine("Данные обновлены.");
        }

        static void DeleteEmployee(ApplicationContext context)
        {
            Console.Write("Введите Id сотрудника для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Некорректный ввод!");
                return;
            }

            var employee = context.Employees.Find(id);
            if (employee == null)
            {
                Console.WriteLine($"Сотрудник с id{0} найден.", id);
                return;
            }

            context.Employees.Remove(employee);
            context.SaveChanges();
            Console.WriteLine("Сотрудник удалён.");
        }

        static void CountAboveAverageSalary(ApplicationContext context)
        {
            var avgSalary = context.Employees.Any() ? context.Employees.Average(e => e.Salary) : 0m;
            var count = context.Employees.Count(e => e.Salary > avgSalary);

            Console.WriteLine($"Средняя зарплата: {avgSalary}");
            Console.WriteLine($"Кол-во сотрудников с зарплатой выше средней: {count}");
        }
    }
}
