// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");


string aFried = "Bill";

Console.WriteLine(aFried);

aFried = "Maira";

Console.WriteLine(aFried);

Console.WriteLine($"hello {aFried}");

string firstfrined = "Gustavo";
string secoundfrined = "Pedro";

Console.WriteLine($" Mu friends are {firstfrined} and {secoundfrined}");

Console.WriteLine($"The name {firstfrined} has {firstfrined.Length}");
Console.WriteLine($"The name {secoundfrined} has {secoundfrined.Length}");

string greeting = "      Hello World!       ";
Console.WriteLine($"[{greeting}]");

string trimmedGreeting = greeting.TrimStart();
Console.WriteLine($"[{trimmedGreeting}]");

trimmedGreeting = greeting.TrimEnd();
Console.WriteLine($"[{trimmedGreeting}]");

trimmedGreeting = greeting.Trim();
Console.WriteLine($"[{trimmedGreeting}]");

string sayHello = "Hello World!";
Console.WriteLine(sayHello);
sayHello = sayHello.Replace("Hello", "Greetings");
Console.WriteLine(sayHello);

Console.WriteLine(sayHello.ToUpper());
Console.WriteLine(sayHello.ToLower());

string songLyrics = "You say goodbye, and I say hello";
Console.WriteLine(songLyrics.Contains("goodbye"));
Console.WriteLine(songLyrics.Contains("greetings"));

int a = 18;
int b = 6;

int c = a + b;
Console.WriteLine(c);