using Shared;

var answer = string.Empty;
var options = new List<string> { "S", "N" };
do
{
    try
    {
        var number1 = ConsoleExtensions.GetInt("Ingrese numero 1:");
        var number2 = ConsoleExtensions.GetInt("Ingrese numero 2:");
        var number3 = ConsoleExtensions.GetInt("Ingrese numero 3:");
       
        if (number1 > number2 && number1 > number3)
        {
            Console.WriteLine($"El numero mayor es {number1}");
        }
        else if (number2 > number1 && number2 > number3)
        {
            Console.WriteLine($"El numero mayor es {number2}");
        }
        else if (number3 > number1 && number3 > number2)
        {
            Console.WriteLine($"El numero mayor es {number3}");
        }
        else
        {
            Console.WriteLine("Los números son iguales o no se pudo determinar un unico mayor");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }

    do
    {
        answer = ConsoleExtensions.GetValidOptions("Desea continuar [S/N]?", options);
    } while (!options.Any(x => x.Equals(answer, StringComparison.CurrentCultureIgnoreCase)));


    Console.Write("Desea continuar [S/N]?");

} while (answer!.Equals("S", StringComparison.CurrentCultureIgnoreCase));



