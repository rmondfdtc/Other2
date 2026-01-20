// See https://aka.ms/new-console-template for more information
using System.Security.Cryptography;

string majorgreeting = "            HI          ";
string greeting = "             HHELELEOEOE WORLD!!!!        ";
Console.WriteLine($"[{majorgreeting} ALSO {greeting}]");

string trimmedMG = majorgreeting.TrimStart();
Console.WriteLine($"[{trimmedMG}]");

trimmedMG = greeting.Trim() + " " + majorgreeting.Trim();
Console.WriteLine($"[{trimmedMG}]");

string sayYes = "Yes";
Console.WriteLine(sayYes);
sayYes = sayYes.Replace("Yes", "Yeah");
Console.WriteLine(sayYes);

Console.WriteLine(sayYes.ToUpper());
Console.WriteLine(sayYes.ToLower());

string songLyrics = "Never going give you up, never let you down";
Console.WriteLine(songLyrics.Contains("Never"));
Console.WriteLine(songLyrics.Contains("this is false btw"));

Console.WriteLine(songLyrics);

songLyrics = songLyrics.Replace("Never", "im").Replace( "never", "im going to");
Console.WriteLine($"opposite day version: {songLyrics}");

int a = 27;
int b = 37;
int c = a + b;
Console.WriteLine(c);