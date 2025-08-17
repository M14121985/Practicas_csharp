// See https://aka.ms/new-console-template for more information

using System;
using System.Numerics;
public class Program {
    public static void Main(string[] args)
    {
        // Entry point of the program
        Console.WriteLine("Welcome to the Console Application!");
        // instanciamos programa asi podemos llamar a las clases que estan en el mismo proyecto
        Program programa = new Program();



        //llamo a la clase arrays
        Arrays arrays = new Arrays();
        arrays.arrays();

        //llamo a la calculadora
        Console.WriteLine("***** LLAMAMOS CLASE CalculadoraBasica*******Vamos a hacer una calculadora básica");
        CalculadoraBasica calculadora = new CalculadoraBasica();
        calculadora.calcular();

        //llamo a la clase IngresarNombre
        Console.WriteLine("***** LLAMAMOS CLASE IngresarNombre*******Vamos a ingresar un nombre");
        IngresarNombre ingresarNombre = new IngresarNombre();
        ingresarNombre.ingresar();
        //llamo al ArraysManipulacion
        ArraysManipulacion arraysManipulacion = new ArraysManipulacion();
        arraysManipulacion.arraySorted();

    }









}
