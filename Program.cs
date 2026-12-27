double kilometros;
Console.WriteLine("ingrese los kilometros que quieras convertir a millas");
while(!double.TryParse(Console.ReadLine(), out kilometros))
{
    Console.WriteLine("ingresaste un valor no valido");
    Console.WriteLine("ingrese los kilometros que quieras convertir a millas");
}
double millas=kilometros*0.621371;
Console.WriteLine($"{kilometros}K = {millas}M");
double celcius;
Console.WriteLine("ingresa los grados celcius que quieras convertir a fahrenheit");
while(!double.TryParse(Console.ReadLine(), out celcius)){
    Console.WriteLine("ingresaste un valor no valido");
    Console.WriteLine("ingresa los grados celcius que quieras convertir a fahrenheit");
}
Double fahrenheit=((celcius*9)/5)+32;
Console.WriteLine($"{celcius}C = {fahrenheit}F");