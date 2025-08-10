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

            Console.WriteLine(clonedDepartment.ToString());
        }

        static T? DeepClone<T>(T obj, JsonSerializerOptions serializerOptions)
        {
            var json = JsonSerializer.Serialize(obj, serializerOptions);

            return JsonSerializer.Deserialize<T>(json, serializerOptions);
        }
    }
}
