using System.Text.Json;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var department = new Department()
            {
                DepartmentName = "Security",
                Employees = new List<Employee>() {
                    new () { EmployeeName = "John Doe" },
                    new () { EmployeeName = "Dan Smith" },
                    new () { EmployeeName = "Mark Webb" },
                }
            };

            var serializerOptions = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var clonedDepartment = DeepClone(department, serializerOptions);

            clonedDepartment.DepartmentName = "Finance";
            clonedDepartment.Employees.Clear();
            clonedDepartment.Employees.AddRange(new[] {
                new Employee() { EmployeeName = "Ben Johnson" },
                new Employee() { EmployeeName = "Liza Rose" },
            });

            Console.WriteLine($"Original department object:\n{department}");
            Console.WriteLine($"\nCloned department object:\n{clonedDepartment}");
        }

        static T? DeepClone<T>(T obj, JsonSerializerOptions serializerOptions)
        {
            var json = JsonSerializer.Serialize(obj, serializerOptions);

            return JsonSerializer.Deserialize<T>(json, serializerOptions);
        }
    }
}
