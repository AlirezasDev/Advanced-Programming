using System;
using System.Collections.Generic;
using System.Linq;

namespace A6
{
    public class GeneralPractitioner : IDoctor, IComparable<GeneralPractitioner>
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Field { get; set; }
        public long Salary { get; set; }
        public string University { get; set; }
        public List<Patient> patients { get; set; } = new List<Patient>();

        public GeneralPractitioner(string firstname, string lastname, string field, long salary, string university)
        {
            Firstname = firstname;
            Lastname = lastname;
            Field = field;
            Salary = salary;
            University = university;
        }

        private int UniversityLevel()
        {
            var parts = University.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length >= 2 && int.TryParse(parts[1], out int level) ? level : 0;
        }

        public string GraduatedFrom()
        {
            var uniName = University.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
            return $"{Firstname} {Lastname} is graduated from {uniName}";
        }

        public string Work() => $"This General Practitioner works on {Field}";

        public static GeneralPractitioner operator +(GeneralPractitioner doc, Patient p)
        {
            if (p != null && (p.Disease.Contains("Cough", StringComparison.OrdinalIgnoreCase)
                || p.Disease.Contains("Sneezing", StringComparison.OrdinalIgnoreCase)
                || p.Disease.Contains("Sore throat", StringComparison.OrdinalIgnoreCase)))
            {
                doc.patients.Add(p);
            }
            return doc;
        }

        public static bool operator <(GeneralPractitioner a, GeneralPractitioner b) => a.UniversityLevel() < b.UniversityLevel();
        public static bool operator >(GeneralPractitioner a, GeneralPractitioner b) => a.UniversityLevel() > b.UniversityLevel();

        public int CompareTo(GeneralPractitioner other)
        {
            double ratioA = patients.Count == 0 ? 0.0 : (double)patients.Count(p => p.Recovered) / patients.Count;
            double ratioB = other.patients.Count == 0 ? 0.0 : (double)other.patients.Count(p => p.Recovered) / other.patients.Count;
            int cmp = ratioA.CompareTo(ratioB);
            return cmp != 0 ? cmp : string.Compare(Firstname, other.Firstname, StringComparison.Ordinal);
        }
    }
}
