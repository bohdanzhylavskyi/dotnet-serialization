using System.Text.Json.Serialization;

namespace JsonSerialization
{
    internal class Employee
    {
        [JsonInclude]
        [JsonPropertyName("name")]
        public readonly string EmployeeName;

        public Employee(string employeeName)
        {

            EmployeeName = employeeName;
        }

        public override bool Equals(object? obj) => Equals(obj as Employee);

        public bool Equals(Employee? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return string.Equals(EmployeeName, other.EmployeeName, StringComparison.Ordinal);
        }

        public override int GetHashCode() =>
            EmployeeName != null ? StringComparer.Ordinal.GetHashCode(EmployeeName) : 0;
    }
}
