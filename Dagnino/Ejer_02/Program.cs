using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejer_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] n = new int[3, 4] { { 12, 10, 18, 12 },
                                       { 13, 14, 18, 8 },
                                       { 14, 15, 18, 10 }};
            //Mostrar la suma de elemebtos por cada fila
            for (int fila = 0; fila < n.GetLength(0); fila++)
            {
                int suma = 0;
                //Recorre las columnas por cada fila
                for (int columna = 0; columna < n.GetLength(1); columna++)
                {
                    suma += n[fila,columna];
                }
                //Imprimir la suma que corresponde a la fila 0
                Console.WriteLine("Suma fila "+fila+": " +suma);
            }
            Console.WriteLine();
        }
    }
}
