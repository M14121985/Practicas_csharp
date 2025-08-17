public class CalculadoraBasica
{




    public void calcular()
    {
        //pido numero 1 y numero 2 y almaceno en variables con readline
        //parseo el valor a int para poder operar con ellos
        Console.WriteLine("Ingresa un numero: ");
        int numero = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingresa un segundo número: ");
        int numero2 = Convert.ToInt32(Console.ReadLine());
        //declaro una variable operacion que va a recibir el valor de la operación
        string operacion;
        Console.WriteLine("Elige una operación: + , -, *, / ");
        operacion = Console.ReadLine();


        switch (operacion)
        {
            case "+":
                Console.WriteLine($"La suma de los dos números es ¨{numero + numero2}");
                break;
            case "-":
                Console.WriteLine($"La resta de los números es {numero - numero2}");
                break;
            case "*":
                Console.WriteLine($"La multiplicación de los números es {numero * numero2}");
                break;
            case "/":
                if (numero2 != 0)
                {
                    Console.WriteLine($"La división de los números es {numero / numero2}");
                }
                else
                {
                    Console.WriteLine("No se puede dividir por cero.");
                }
                break;
            default:
                Console.WriteLine("Operación no válida. Por favor, elige +, -, *, o /.");
                break;

        }


        //verifico si el numero es entero 
    


        Console.WriteLine(numero.GetType);
        string resultado =numero is int ? "ES UN ENTERO" : "NO ES UN ENTERO";
        Console.WriteLine(resultado);








    }
    




    
}