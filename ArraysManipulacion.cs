public class ArraysManipulacion
{


   public void arraySorted()
   {
      string[] apellidos =
      {
         "fernandez","suarez","lopez","rodriguez","hernandez",
         "perez","gomez","martinez","diaz","alvarez"
      };
      Console.WriteLine(" recorrido con for Los apellidos ordenados son: ");
      Array.Sort(apellidos);
      for (int i=0; i<apellidos.Length; i++)
      {
         Console.WriteLine(apellidos[i]);
      }
      
      Console.WriteLine(" recorrido con foreach Los apellidos ordenados son: ");
      foreach(string a in apellidos)
      {
         Console.WriteLine(a);
      }
      
      string[] nombres = ["matias", "juan", "pedro", "maria", "ana"]; 
      Array.Sort(nombres);
      foreach(string n in nombres)
      {
         Console.WriteLine(n);
      }

      
      
      
      
      

   }
   




}