using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace ExceptionHandling
{
}

namespace A5
{
    public class ExceptionHandler
    {
        public string ErrorMsg { get; set; }
        public readonly bool DoNotThrow;
        private string _Input;
        public string FinallyBlockStringOut;

        public string Input
        {
            get
            {
                try
                {
                    if (_Input == null)
                    {
                        _ = _Input.Length;
                    }
                    return _Input;
                }
                catch
                {
                    if (!DoNotThrow)
                        throw;
                    ErrorMsg = "Caught exception in GetMethod";
                }
                return null;
            }
            set
            {
                try
                {
                    if (value == null)
                    {
                        _ = value.Length;
                    }
                    _Input = value;
                }
                catch
                {
                    if (!DoNotThrow)
                        throw;
                    ErrorMsg = "Caught exception in SetMethod";
                }
            }
        }

        public ExceptionHandler(
            string input,
            bool causeExceptionInConstructor,
            bool doNotThrow = false)
        {
            DoNotThrow = doNotThrow;
            _Input = input;
            try
            {
                if (causeExceptionInConstructor)
                {
                    string s = null;
                    _ = s.Length;
                }
            }
            catch
            {
                if (!DoNotThrow)
                    throw;
                ErrorMsg = "Caught exception in constructor";
            }
        }

        public void OverflowExceptionMethod()
        {
            try
            {
                checked
                {
                    int val = int.Parse(_Input);
                    _ = val + 1;
                }
            }
            catch (OverflowException e)
            {
                if (!DoNotThrow)
                    throw;
                ErrorMsg = $"Caught exception {e.GetType()}";
            }
        }

        public void FormatExceptionMethod()
        {
            try
            {
                _ = int.Parse(_Input);
            }
            catch (FormatException e)
            {
                if (!DoNotThrow)
                    throw;
                ErrorMsg = $"Caught exception {e.GetType()}";
            }
        }

        public void FileNotFoundExceptionMethod()
        {
            try
            {
                if (_Input == "10")
                {
                    return;
                }
                using var stream = File.OpenRead(_Input);
            }
            catch (FileNotFoundException e)
            {
                if (!DoNotThrow)
                    throw;
                ErrorMsg = $"Caught exception {e.GetType()}";
            }
        }

        public void IndexOutOfRangeExceptionMethod()
        {
            try
            {
                int[] arr = new int[1];
                int index = int.Parse(_Input);
                _ = arr[index];
            }
            catch (IndexOutOfRangeException e)
            {
                if (!DoNotThrow)
                    throw;
                ErrorMsg = $"Caught exception {e.GetType()}";
            }
        }

        public void OutOfMemoryExceptionMethod()
        {
            try
            {
                int size = int.Parse(_Input);
                int[] arr = new int[size];
                _ = arr.Length;
            }
            catch (OutOfMemoryException e)
            {
                if (!DoNotThrow)
                    throw;
                ErrorMsg = $"Caught exception {e.GetType()}";
            }
        }

        public void MultiExceptionMethod()
        {
            try
            {
                int n = int.Parse(_Input);
                if (n == 0)
                {
                    return;
                }
                int[] arr = new int[n];
                _ = arr[n];
            }
            catch (IndexOutOfRangeException e)
            {
                if (!DoNotThrow)
                    throw;
                ErrorMsg = $"Caught exception {e.GetType()}";
            }
            catch (OutOfMemoryException e)
            {
                if (!DoNotThrow)
                    throw;
                ErrorMsg = $"Caught exception {e.GetType()}";
            }
        }

        public void FinallyBlockMethod(string s)
        {
            StringBuilder sb = new StringBuilder();
            StringWriter swr = new StringWriter(sb);
            try
            {
                swr.Write("InTryBlock:");
                if (s == "ugly")
                {
                    return;
                }
                swr.Write($"{s}:{s.Length}:DoneWriting");
            }
            catch (NullReferenceException nre)
            {
                swr.Write($":{nre.Message}");
                if (!DoNotThrow)
                    throw;
            }
            finally
            {
                swr.Write(":InFinallyBlock");
                swr.Dispose();
                FinallyBlockStringOut = sb.ToString();
            }
            FinallyBlockStringOut += ":EndOfMethod";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void NestedMethods()
        {
            MethodA();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MethodA()
        {
            MethodB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MethodB()
        {
            MethodC();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MethodC()
        {
            MethodD();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MethodD()
        {
            throw new NotImplementedException();
        }

        public static void ThrowIfOdd(int n)
        {
            if (n % 2 != 0)
            {
                throw new InvalidDataException();
            }
        }
    }
}
