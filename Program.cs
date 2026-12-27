double kilometros;
Console.WriteLine("ingrese los kilometros que quieras convertir a millas");
while(!double.TryParse(Console.ReadLine(), out kilometros))
{
    Console.WriteLine("ingresaste un valor no valido");
    Console.WriteLine("ingrese los kilometros que quieras convertir a millas");
}
double millas=kilometros*0.621371;
Console.WriteLine($"{kilometros} kilometros son {millas} millas.");