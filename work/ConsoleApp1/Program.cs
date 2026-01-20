// See https://aka.ms/new-console-template for more information
using System.ComponentModel;
string majorgreeting = "            HI          ";
string greeting = "             HHELELEOEOE WORLD!!!!        ";
Console.WriteLine($"[{majorgreeting} ALSO {greeting}]");

string trimmedMG = majorgreeting.TrimStart();
Console.WriteLine($"[{trimmedMG}]");

trimmedMG = greeting + majorgreeting.TrimEnd();
Console.WriteLine($"[{trimmedMG}]");

string aFriend = "Bill";
Console.WriteLine("My friend name is " + aFriend + ".");

string aEnemy = "Jill";
Console.WriteLine("And My enemy name is " + aEnemy + ".");

string stranger = "Mark";
Console.WriteLine("Oh hi " + stranger + "!" );

Console.WriteLine($"Screw off {aEnemy}!");

string favoritefood = "pizza";
string goodfood = "fried chicken";
Console.WriteLine($"I think that {favoritefood}, is better then {goodfood} just imo");

Console.WriteLine($"Idk {aEnemy}");