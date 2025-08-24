using Shared;

var answer = string.Empty;
var options = new List<string> { "S", "N" };

do
{
 var desks = ConsoleExtensions.GetInt("Numero de escritorios:");
    var valueToPay = CalculateValue(desks);
    Console.WriteLine($"El valor a pagar es {valueToPay:C2}");

    do
    {
        answer = ConsoleExtensions.GetValidOptions("Desea continuar [S/N]?", options);
    }
    while (!options.Any(x => x.Equals(answer, StringComparison.CurrentCultureIgnoreCase)));

}
while (answer!.Equals("S", StringComparison.CurrentCultureIgnoreCase));

decimal CalculateValue(int desks)
{
    float discount;
    if (desks < 5)
    {
        discount = 0.10f;
    }
    else if (desks > 10)
    {
        discount = 0.20f;
    }
    else
    {
        discount = 0.40f;
    }
     return desks * 650000M * (decimal)(1 - discount);
}

Console.WriteLine("Gracias por usar el programa");
