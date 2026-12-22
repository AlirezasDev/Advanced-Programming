using System;
using System.Collections.Generic;
using System.Linq;

namespace A6
{
    public class Surgeon : IDoctor, IComparable<Surgeon>
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Field { get; set; }
        public long Salary { get; set; }
        public string University { get; set; }
        public List<Patient> patients { get; set; } = new List<Patient>();

        public Surgeon(string firstname, string lastname, string field, long salary, string university)
        {
            Firstname = firstname;
            Lastname = lastname;
            Field = field;
            Salary = salary;
            University = university;
        }

        public string GraduatedFrom()
        {
            var uniName = University.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
            return $"{Firstname} {Lastname} is graduated from {uniName}";
        }

        public string Work() => $"This Surgeon works on {Field}";

        public static Surgeon operator +(Surgeon doc, Patient p)
        {
            if (p != null && (p.Disease.Contains("Cancer", StringComparison.OrdinalIgnoreCase)
                || p.Disease.Contains("Appendix", StringComparison.OrdinalIgnoreCase)
                || p.Disease.Contains("Kidney", StringComparison.OrdinalIgnoreCase)))
            {
                doc.patients.Add(p);
            }
            return doc;
        }

        public static bool operator <(Surgeon a, Surgeon b) => a.patients.Count < b.patients.Count;
        public static bool operator >(Surgeon a, Surgeon b) => a.patients.Count > b.patients.Count;

        public int CompareTo(Surgeon other)
        {
            double ratioA = patients.Count == 0 ? 0.0 : (double)patients.Count(p => p.Recovered) / patients.Count;
            double ratioB = other.patients.Count == 0 ? 0.0 : (double)other.patients.Count(p => p.Recovered) / other.patients.Count;
            int cmp = ratioA.CompareTo(ratioB);
            return cmp != 0 ? cmp : string.Compare(Firstname, other.Firstname, StringComparison.Ordinal);
        }
    }
}
