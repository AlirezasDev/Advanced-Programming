using System;
using System.Collections.Generic;
using System.Linq;

namespace cs
{
    public class Program
    {
        public static void Let(out int a, ref int b)
        {
            a = b;
        }

        public static void Square(ref int a)
        {
            a *= a;
        }

        public static void Swap(ref int a, ref int b)
        {
            int tmp = a;
            a = b;
            b = tmp;
        }

        public static void SwapArray(int[] a, int[] b)
        {
            int len = Math.Min(a.Length, b.Length);
            for (int i = 0; i < len; i++)
            {
                int tmp = a[i];
                a[i] = b[i];
                b[i] = tmp;
            }
        }

        public static int MaximumValue(params int[] values)
        {
            if (values == null || values.Length == 0)
            {
                throw new ArgumentException("At least one value is required.", nameof(values));
            }
            int max = values[0];
            for (int i = 1; i < values.Length; i++)
            {
                if (values[i] > max)
                {
                    max = values[i];
                }
            }
            return max;
        }

        public static int[] CommonIntegerElements(int[] a, int[] b)
        {
            var setB = new HashSet<int>(b);
            var common = a.Where(setB.Contains).Distinct().OrderBy(x => x).ToArray();
            return common;
        }

        public static string[] CommonStringElements(string[] a, string[] b)
        {
            var setB = new HashSet<string>(b);
            var common = a.Where(setB.Contains).Distinct().OrderBy(s => s, StringComparer.Ordinal).ToArray();
            return common;
        }

        public static T[] CommonElements<T>(T[] a, T[] b)
        {
            var setB = new HashSet<T>(b);
            var result = new List<T>();
            var seen = new HashSet<T>();
            foreach (var item in a)
            {
                if (setB.Contains(item) && seen.Add(item))
                {
                    result.Add(item);
                }
            }
            return result.ToArray();
        }
    }
}
