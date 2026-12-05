# advent of code 2026

https://adventofcode.com/2026

will be using C# this year,

going back to my "roots",

gotta preserve my ability to code and think fast in the age of AI,

gotta preserve the joy of coding by hand

## recipes

### c# dotnet

setup:
```bash
dotnet new console -o ProjectName # this also creates dir ProjectName
dotnet run
```

io:
```c#
// user input
Console.Write("input: ");
var input = Console.ReadLine();

// file input - entire file into one string
string content = System.IO.File.ReadAllText("path/to/file.txt");
Console.WriteLine(content);

// file input - all lines into string array
string[] lines = System.IO.File.ReadAllLines("path/to/file.txt");
foreach (string line in lines)
    Console.WriteLine(line);

// file input - (large files > 100MB) stream line by line
foreach (string line in System.IO.File.ReadLines("path/to/largefile.txt"))
    Console.WriteLine(line);

// console output
Console.WriteLine("hello " + input);
```

gitignore:
```gitignore
bin
obj
```

