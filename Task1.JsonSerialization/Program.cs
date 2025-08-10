using System.Text.Json;
using System.Text.Json.Serialization;

namespace JsonSerialization
{
    internal class Program
    {
        private static string Filename = "department.json";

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
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true,
            };

            SerializeObjectToFile(department, Filename, serializerOptions);

            var deserializedDepartment = DeserializeObjectFromFile<Department>(Filename, serializerOptions);

            if (department.Equals(deserializedDepartment))
            {
                Console.WriteLine("\nSerialization-deserialization completed successfully, and the resulting object is identical to the original.");
            } else
            {
                Console.WriteLine("\nSerialization/deserialization failed — the deserialized object does not match the original.\n");
                Console.WriteLine($"Original object stringified:\n{department.ToString()}\n");
                Console.WriteLine($"Deserialized object stringified:\n{deserializedDepartment.ToString()}\n");
            }
        }

        static private void SerializeObjectToFile<T>(T obj, string filename, JsonSerializerOptions serializerOptions)
        {
            var serializedObj = JsonSerializer.Serialize(obj, serializerOptions);

            Console.WriteLine($"Serialized object to be written to file:\n{serializedObj}");

            File.WriteAllText(filename, serializedObj);
        }

        static private T? DeserializeObjectFromFile<T>(string filename, JsonSerializerOptions serializerOptions)
        {
            return JsonSerializer.Deserialize<T>(
                File.ReadAllText(filename),
                serializerOptions
            );
        }
    }
}
