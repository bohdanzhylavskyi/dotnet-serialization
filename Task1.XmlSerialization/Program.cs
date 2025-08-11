using System.Xml.Serialization;
using XmlSerialization;

namespace Task1.XmlSerialization
{
    internal class Program
    {
        private static string Filename = "department.xml";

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

            var serializer = new XmlSerializer(typeof(Department));

            using (var writer = new StreamWriter(Filename))
            {
                serializer.Serialize(writer, department);
            }

            Console.WriteLine("Serialized department:\n");
            Console.WriteLine(File.ReadAllText(Filename)); // simplified approach just to show serialization result

            using (var reader = new StreamReader(Filename))
            {
                var deserializedDepartment = (Department) serializer.Deserialize(reader);

                if (department.Equals(deserializedDepartment))
                {
                    Console.WriteLine("\nSerialization-deserialization completed successfully, and the resulting object is identical to the original.");
                }
                else
                {
                    Console.WriteLine("\nSerialization/deserialization failed — the deserialized object does not match the original.\n");
                    Console.WriteLine($"Original object stringified:\n{department}\n");
                    Console.WriteLine($"Deserialized object stringified:\n{deserializedDepartment}\n");
                }
            }
        }
    }
}
