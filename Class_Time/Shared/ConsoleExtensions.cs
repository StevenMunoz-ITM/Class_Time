namespace Shared

{
    public class ConsoleExtensions
    {
        public static int GetInt(string message)
        {
            Console.Write(message);
            var input = Console.ReadLine(); 
            if (int.TryParse(input, out int result)) 
            {
                return result;
            }

            throw new Exception("El valor ingresado no es un numero entero");
        }

        public static float GetFloat(string message) 
        {
            Console.Write(message);
            var input = Console.ReadLine();
            if (float.TryParse(input, out float numberFloat))
            {
                return numberFloat;
            }
           
            return 0;
        }

        public static decimal GetDecimal(string message)
        {
            Console.Write(message);
            var input = Console.ReadLine();
            if (decimal.TryParse(input, out decimal numberDecimal))
            {
                return numberDecimal;
            }

            return 0;
        }


        public static string? GetString(string message)
        {
            Console.Write(message);
            var text = Console.ReadLine();
            { 
                return text!;
            }
           
            
        }

            

        public static string? GetValidOptions(string message, List<string> options)
        {
            {
                Console.Write(message);
                var answer = Console.ReadLine();
                if (options.Any(x => x.ToUpper().Equals(answer, StringComparison.CurrentCultureIgnoreCase)))
                {
                    return answer;
                }
                return null;
              
            }
        }
    }
}
            
        
    




