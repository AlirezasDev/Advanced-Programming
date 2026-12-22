using System;
using System.Runtime.InteropServices;

namespace A4_cs
{
    [Flags]
    public enum Config
    {
        None = 0,
        Cpu = 1,
        Memory = 2,
        Graphic = 4
    }

    public class MemoryHeap
    {
        private byte[] _buffer;

        public void Allocate(int bytes)
        {
            _buffer = new byte[bytes];
        }

        public void DeAllocate()
        {
            _buffer = null;
        }
    }

    public class Memory
    {
        public int? Capacity { get; set; }
        public int? Pins { get; set; }
        public string Type { get; set; }

        public Memory(int? capacity, int? pins, string type)
        {
            Capacity = capacity;
            Pins = pins;
            Type = type;
        }
    }

    public class Graphic
    {
        public int? Size { get; set; }
        public string Coprocessor { get; set; }
        public string Type { get; set; }

        public Graphic(int? size, string coprocessor, string type)
        {
            Size = size;
            Coprocessor = coprocessor;
            Type = type;
        }
    }

    public class Cpu
    {
        public string Model { get; set; }
        public double? Weight { get; set; }
        public string Speed { get; set; }

        public Cpu(string model, double? weight, string speed)
        {
            Model = model;
            Weight = weight;
            Speed = speed;
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Struct_Size5
    {
        public int A;
        public byte B;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Struct_Size10
    {
        public long A;
        public short B;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Struct_Size12
    {
        public long A;
        public int B;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Struct_Size105
    {
        public Struct_Size10 S1, S2, S3, S4, S5, S6, S7, S8, S9, S10;
        public Struct_Size5 S11;
    }

    public class Program
    {
        public static string ChooseBest(Config c)
        {
            if (c == (Config.Memory | Config.Graphic | Config.Cpu))
                return "Excellent";
            if (c == (Config.Memory | Config.Graphic) || c == (Config.Memory | Config.Cpu))
                return "Very Good";
            if (c == Config.Memory)
                return "Good";
            return "Not Bad";
        }

        public static void SwapConfigs(object o1, object o2)
        {
            if (o1 is Memory m1 && o2 is Memory m2)
            {
                (m1.Capacity, m2.Capacity) = (m2.Capacity, m1.Capacity);
                (m1.Pins, m2.Pins) = (m2.Pins, m1.Pins);
                (m1.Type, m2.Type) = (m2.Type, m1.Type);
            }
            else if (o1 is Graphic g1 && o2 is Graphic g2)
            {
                (g1.Size, g2.Size) = (g2.Size, g1.Size);
                (g1.Coprocessor, g2.Coprocessor) = (g2.Coprocessor, g1.Coprocessor);
                (g1.Type, g2.Type) = (g2.Type, g1.Type);
            }
            else if (o1 is Cpu c1 && o2 is Cpu c2)
            {
                (c1.Model, c2.Model) = (c2.Model, c1.Model);
                (c1.Weight, c2.Weight) = (c2.Weight, c1.Weight);
                (c1.Speed, c2.Speed) = (c2.Speed, c1.Speed);
            }
        }
    }
}
