using System.Text.Json;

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
                    new ("John Doe"),
                    new ("Dan Smith"),
                    new ("Mark Webb"),
                }
            };

            var serializerOptions = new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true,
            };

            SerializeObjectIntoFile(department, Filename, serializerOptions);

            var deserializedDepartment = DeserializeObjectFromFile<Department>(Filename, serializerOptions);

            if (department.Equals(deserializedDepartment))
            {
                Console.WriteLine("\nSerialization-deserialization completed successfully, and the resulting object is identical to the original.\n");
            } else
            {
                Console.WriteLine("\nSerialization/deserialization failed — the deserialized object does not match the original.\n");
                Console.WriteLine($"Original object stringified:\n{department}\n");
                Console.WriteLine($"Deserialized object stringified:\n{deserializedDepartment}\n");
            }
        }

        static private void SerializeObjectIntoFile<T>(T obj, string filename, JsonSerializerOptions serializerOptions)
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
