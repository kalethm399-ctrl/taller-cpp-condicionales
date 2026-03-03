// 

using System.Text.RegularExpressions;

Console.WriteLine("Ingrese la temperatura que desea convertir:");
double temperatura = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Ingrese la unidad de temperatura (C para Celsius, F para Fahrenheit, K para Kelvin , R para Rankine):");
string unidad = Console.ReadLine()!.ToUpper() ;

if (unidad == "C")
{
    double fahrenheit = Math.Round((temperatura * 9 / 5) + 32, 2);
    double kelvin = Math.Round(temperatura + 273.15, 2);
    double rankine = Math.Round((temperatura + 273.15) * 9 / 5, 2);
    Console.WriteLine($"{temperatura} °C es igual a {fahrenheit} °F, {kelvin} K y {rankine} °R.");
}
else if (unidad == "F")
{
    double celsius = Math.Round((temperatura - 32) * 5 / 9, 2);
    double kelvin = Math.Round(celsius + 273.15, 2);
    double rankine = Math.Round(temperatura * 9 / 5, 2);
    Console.WriteLine($"{temperatura} °F es igual a {celsius} °C, {kelvin} K y {rankine} °R.");
}
else if (unidad == "K")
{
    double celsius = Math.Round(temperatura - 273.15, 2);
    double fahrenheit = Math.Round((celsius * 9 / 5) + 32, 2);
    double rankine = Math.Round(temperatura * 9 / 5, 2);
    Console.WriteLine($"{temperatura} K es igual a {celsius} °C, {fahrenheit} °F y {rankine} °R.");
}
else if (unidad == "R")
{
    double celsius = Math.Round((temperatura - 491.67) * 5 / 9, 2);
    double fahrenheit = Math.Round(temperatura - 459.67, 2);
    double kelvin = Math.Round(temperatura * 5 / 9, 2);
    Console.WriteLine($"{temperatura} °R es igual a {celsius} °C, {fahrenheit} °F y {kelvin} K.");
}
else
{
    Console.WriteLine("Unidad de temperatura no válida. Por favor, ingrese C, F, K o R.");
}