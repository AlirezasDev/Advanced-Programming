# Advanced Programming (AP)

[![.NET 8](https://img.shields.io/badge/C%23-.NET%208-purple.svg)]() [![C++11](https://img.shields.io/badge/C%2B%2B-11-blue.svg)]() [![Python](https://img.shields.io/badge/Python-3.x-blue.svg)]()

Course assignments for **Advanced Programming** (Spring 2020, Iran University of Science and Technology, Instructor: Dr. Sauleh Eetemadi).

Course page: https://www.sauleh.ir/ap98/

## Repository Structure

| Folder | Topic | Language / Stack |
| --- | --- | --- |
| `A1/` | Programming fundamentals, `ref`/`out`, variadic and generic methods | C#, C++, Python |
| `A2/` | Object-Oriented Programming: Store/Cart/Category/Product and Messaging | C#, Python |
| `A3/` | File I/O and Enigma cipher decryption + defense force analyzer (30 messages) | C# |
| `A4/` | Value types vs reference types, `[Flags]` enums, struct memory layout, GC heap | C# |
| `A5/` | Exception handling, `try`/`catch`/`finally`, call stack propagation | C# |
| `A6/` | Interfaces (`IPerson`, `IDoctor`, `IComparable`) and operator overloading | C# |
| `A7/` | Generic collections (`MyStack<T>`, `MyQueue<T>`), `IEnumerable<T>`, conversions | C# |
| `A8/` | Delegates, events, `FileSystemWatcher`, `Thread`, `ThreadPool`, `Task`, `async`/`await`, `lock` | C# |
| `A9/` | LINQ data analysis over Kaggle IMDB movie dataset | C# |
| `A10/` | Inheritance, polymorphism, LINQ, and asynchronous `Task<long>` library management | C# |
| `A11/` | Expression-tree OOP Calculator and State Design Pattern calculator | C# |

## Running the Tests

### C# (.NET 8)

Run all 11 assignments via the root solution:

```bash
dotnet test Advanced-Programming.sln
```

### C++ and Python (A1, A2)

```bash
g++ -std=c++11 A1/cpp/A1_test.cpp -o a1_test && ./a1_test
pytest -v A1/python/A1_test.py A2/A2_python/A2_test.py
```

## License & Contact

- **License:** See repository `LICENSE` file (if present); otherwise all rights reserved for educational/portfolio viewing.
- **Author:** [Alireza Sepehri](https://github.com/AlirezasDev) · [LinkedIn](https://www.linkedin.com/in/alsep/) · [alsep.ir](https://alsep.ir)
