using System;
using System.Collections.Generic;
using System.Linq;

namespace A6
{
    public class Doctors<T> where T : IDoctor, IComparable<T>
    {
        public List<T> Doctor { get; set; } = new List<T>();

        public void AddDoctor(T doc)
        {
            if (doc != null)
            {
                Doctor.Add(doc);
            }
        }

        public List<string> ListOfRecoveredPatients()
        {
            var result = new List<string>();
            foreach (var doc in Doctor)
            {
                foreach (var p in doc.patients)
                {
                    if (p.Recovered)
                    {
                        result.Add($"{p.Firstname} {p.Lastname}");
                    }
                }
            }
            return result;
        }

        public List<string> SortDoctors()
        {
            var sorted = new List<T>(Doctor);
            sorted.Sort();
            return sorted.Select(d => $"{d.Firstname} {d.Lastname}").ToList();
        }
    }
}
