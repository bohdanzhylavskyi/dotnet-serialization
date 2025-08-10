using System.Text.Json.Serialization;

namespace JsonSerialization
{
    internal class Employee
    {
        [JsonPropertyName("name")]
        public required string EmployeeName
        {
            get;
            init;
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
