using Shared;

var answer = string.Empty;
var options = new List<string> { "S", "N" };

do
{

    var name = ConsoleExtensions.GetString("Ingrese el nombre del empleado......:");
    var hoursWorked = ConsoleExtensions.GetDecimal("Ingrese las horas trabajadas:");
    var hourvalue = ConsoleExtensions.GetDecimal("Ingrese el valor por hora.....:");
    var salaryMinimum = ConsoleExtensions.GetDecimal("Ingrese el salario minimo.:");
    var salary = hoursWorked * hourvalue;
    if (salary < salaryMinimum)
    {
        Console.WriteLine($"Nombre...   ........:{name}");
        Console.WriteLine($"Salario....:{salaryMinimum:C2}");
    }
    else
    {
        Console.WriteLine($"Nombre..............:{name}");
        Console.WriteLine($"Salario...........:{salary:C2}");
    }
    do
    {
        answer = ConsoleExtensions.GetValidOptions("Desea continuar [S/N]?", options);
    }
    while (!options.Any(x => x.Equals(answer, StringComparison.CurrentCultureIgnoreCase)));

}
while (answer!.Equals ("S", StringComparison.CurrentCultureIgnoreCase));

Console.WriteLine("Gracias por usar el programa");
