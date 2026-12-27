double kilometros;
double millas;
double Celcius;
double Fahrenheit;
string respuesta="";
Console.WriteLine("------conversor de unidades------");
while(respuesta!="5")
{
    Console.WriteLine("ingrese uno de los siguientes numeros para selecionar que unidades convertir");
    Console.WriteLine("1.Kilometros a millas\n2.Millas a kilometros\n3.Celcius a Fahrenheit\n4.Fahrenheit a Celcius\n5.Salir");
    respuesta=Console.ReadLine()!;
    while(respuesta != "1" && respuesta!= "2" &&respuesta!= "3" &&respuesta!= "4" &&respuesta!= "5")
    {
        Console.WriteLine("ingresaste un valor no valido, intentalo de nuevo");
        respuesta=Console.ReadLine()!;
    }
    if (respuesta == "1")
    {
        Console.WriteLine("ingrese los kilometros que quieras convertir a millas");
        while(!double.TryParse(Console.ReadLine(), out kilometros))
        {
            Console.WriteLine("ingresaste un valor no valido, intentalo de nuevo");
        }
        millas=kilometros*0.621371;
        Console.WriteLine($"{kilometros:F1}K = {millas:F1}M"); 
    }
    if (respuesta == "2")
    {
        Console.WriteLine("ingresa las millas que quieras convertir a kilometros");
        while(!double.TryParse(Console.ReadLine(), out millas))
        {
            Console.WriteLine("ingresaste un valor no valido, intentalo de nuevo");
        }
        kilometros=millas*1.60934;
        Console.WriteLine($"{millas:F1}M = {kilometros:F1}K"); 

    }
    if (respuesta == "3")
    {
        Console.WriteLine("ingresa los grados Celcius que quieras convertir a Fahrenheit");
        while(!double.TryParse(Console.ReadLine(),out Celcius))
        {
            Console.WriteLine("ingresaste un valor no valido, intentalo de nuevo");
        }
        Fahrenheit=((Celcius*9)/5)+32;
        Console.WriteLine($"{Celcius:F1}C = {Fahrenheit:F1}F");
    }
    if (respuesta == "4")
    {
        Console.WriteLine("ingrese los grados fahrenheint que quieras convertir a Celcius");
        while(!double.TryParse(Console.ReadLine(), out Fahrenheit))
        {
            Console.WriteLine("ingresaste un valor no valido, intentalo de nuevo");
        }
        Celcius=(Fahrenheit-32)*5/9;
        Console.WriteLine($"{Fahrenheit:F1}F = {Celcius:F1}C");
    }
    if (respuesta=="5")
    {
        Console.WriteLine("programa terminado");
    }
}
