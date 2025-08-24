using Shared;

var answer = string.Empty;
var options = new List<string> { "S", "N" };
do
{
    try 
    {
        var number = ConsoleExtensions.GetInt("Ingrese numero entero:");
        if (number % 2 == 0)
        {
            Console.WriteLine($"el numero {number} es par");
        }
        else
        {
            Console.WriteLine($"el numero {number} es impar");
        }
    } 
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);  
    }
    do
    {
        answer = ConsoleExtensions.GetValidOptions("Desea continuar [S/N]?",options);
    } while (!options.Any(x => x.Equals(answer, StringComparison.CurrentCultureIgnoreCase)));
   

    Console.Write("Desea continuar [S/N]?");
    
} while (answer!.Equals("S", StringComparison.CurrentCultureIgnoreCase));
              