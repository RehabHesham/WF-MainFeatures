// See https://aka.ms/new-console-template for more information
using MainFeatures;

Console.WriteLine("Hello, World!");


#region Partial Classes

// When the class contains alot of code to be in one file
// when more than one entity responsable for changes in class

Student std = new Student(10,"Ali");


std.Name = "Ali Ahmed";


Console.WriteLine(std.ToString());
#endregion