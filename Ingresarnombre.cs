public class IngresarNombre
{

    public void ingresar()
    {

        Console.WriteLine("Hello, World!");
        //declaro la vacante vacía
        String nombre = "";
        Console.Write("escribe tu nombre:  ");
        //recibo el nombre del usuario que entró en  la consola
        nombre = Console.ReadLine();
        Console.WriteLine($"hola tu nombre es {nombre}");

        //verifico si el nombre es un string
        Console.WriteLine(nombre.GetType());
        string resultado = nombre is string ? "ES UN STRING" : "NO ES UN STRING";
        Console.WriteLine(resultado);
    }














}








