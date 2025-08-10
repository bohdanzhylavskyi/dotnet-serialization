using System.Text.Json.Serialization;

namespace JsonSerialization
{
    internal class Department
    {
        [JsonPropertyName("name")]
        public required string DepartmentName
        {
            get;
            init;
        }

        public required List<Employee> Employees
        {
            get;
            init;
        }

        public override string ToString()
        {
            var lines = new string[]
            {
                $"Department name: {DepartmentName}",
                $"Employees: {(Employees != null ? string.Join(", ", Employees.Select(e => e.EmployeeName)) : "-")}"
            };

            return string.Join("\n", lines);
        }

        public override bool Equals(object? obj) => Equals(obj as Department);

        public bool Equals(Department? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return string.Equals(DepartmentName, other.DepartmentName, StringComparison.Ordinal) &&
                (
                    Employees == other.Employees ||
                    (Employees != null && other.Employees != null && Employees.SequenceEqual(other.Employees))
                );
        }

        public override int GetHashCode()
        {
            int hash = DepartmentName != null ? StringComparer.Ordinal.GetHashCode(DepartmentName) : 0;
            foreach (var employee in Employees)
                hash = HashCode.Combine(hash, employee.GetHashCode());

            return hash;
        }
    }
}
