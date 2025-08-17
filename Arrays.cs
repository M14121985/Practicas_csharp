
public class Arrays
{
    //utilizo el archivo Program.cs como punto de entrada al programa a todas las clases por eso no uso Main aquí
    //en este caso no es necesario el Main porque la clase Arrays se llama desde Program.cs
    /*
            public static void Main(String[] args)
            {

                Arrays arrays = new Arrays();
                arrays.arrays();

        }
        */

    public void arrays()
    {


        int[] numeros3 = new int[5];
        numeros3[0] = 1;
        numeros3[1] = 21;
        numeros3[2] = 24;
        numeros3[3] = 27;
        numeros3[4] = 23;

        // otra forma de declarar un array
        int[] numeros1 = { 1, 2, 3, 4, 56, 78, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
        //otra forma de declarar un array
        int[] numeros2 = [4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20];
        Console.WriteLine("Los números del array numeros 2 con corchetes son: ");
        for (int i = 0; i < numeros2.Length; i++)
        {
            Console.WriteLine($"el numero en la posición {i} es el --> {numeros2[i]}");


        }
        Console.WriteLine("Los números del array numeros 1 con llaves son: ");
        foreach(int n in numeros1)
        {

            Console.WriteLine($"el numero es --> {n}");


        }


    }



}



