// using System;

// class Program {
//     public static void Ordenar(int[] arr) {
//         Array.Sort(arr);
//     }

//     public static void Main(string[] args) {
//         int[] myArray = { 6, 2, 4, 30, 7, 92, 12 };

//         Console.WriteLine("Elementos do array antes da ordenação:");
//         foreach (int n in myArray) {
//             Console.WriteLine(n);
//         }

//         Ordenar(myArray);

//         Console.WriteLine("Elementos do array após a ordenação crescente:");
//         foreach (int n in myArray) {
//             Console.WriteLine(n);
//         }
//     }
// }

using System;

class Program {
    public static void Ordenar(int[] arr) {
        for(int i = 0; i < arr.Length - 1; i++)
      {
          for(int j = i+1; i < arr.Length; j++)
          {
             if (arr[i] > arr[j])
            {
              int troca = arr[i];
              arr[i] = arr[j];
              arr[j] = troca;
            }
          }
      }
    }

    public static void Main(string[] args) {
        int[] myArray = { 6, 2, 4, 30, 7, 92, 12 };

        Console.WriteLine("Elementos do array antes da ordenação:");
        foreach (int n in myArray) {
            Console.WriteLine(n);
        }

        Ordenar(myArray);

        Console.WriteLine("Elementos do array após a ordenação crescente:");
        foreach (int n in myArray) {
            Console.WriteLine(n);
        }
    }
}