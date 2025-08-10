using System.Xml.Serialization;

namespace XmlSerialization
{
    public class Employee
    {
        [XmlAttribute("name")]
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
