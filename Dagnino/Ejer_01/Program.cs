using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejer_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int valor_1, nroFilas, nroColumnas, suma = 0, mayor = 0;
            //Arreglo bidimensional con valores fijos
            int[,] n=new int[3, 4] { { 12, 10, 18, 12 }, 
                                     { 13, 14, 18, 8 }, 
                                     { 14, 15, 18, 10 } };
            int menor=n[0,0];

            //Extraer el valot de la fila 2 columna 3
            valor_1 = n[2, 3];
            Console.WriteLine(valor_1);

            //n.GetLength(0) retorna el numero de filas
            nroFilas = n.GetLength(0);
            //n.GetLength(1) retorna el numero de columnas
            nroColumnas=n.GetLength(1);

            Console.WriteLine("numero de filas: "+nroFilas);
            Console.WriteLine("numero de columnas: "+nroColumnas);
            Console.WriteLine();

            //Recorremos el arreglo
            for (int fila = 0; fila < nroFilas; fila++)
            {
                //Recorre las columnas por cada fila
                for (int columna = 0; columna < nroColumnas; columna++)
                {
                    Console.Write(n[fila, columna]+"\t");
                }
                //Terminó el recorrido de una fila
                Console.WriteLine();
            }
            Console.WriteLine();

            //Calcular la suma, promedio, mayor y menor
            for (int fila=0; fila < nroFilas; fila++)
            {
                for(int columna = 0;columna < nroColumnas;columna++)
                {
                    //Calculamos la suma
                    suma += n[fila, columna];

                    //Calculamos el mayor
                    if (mayor < n[fila, columna])
                        mayor = n[fila, columna];

                    //Calculamos el menor
                    if (menor>n[fila, columna])
                        menor= n[fila, columna];
                }
            }
            Console.WriteLine("Suma: "+suma);
            Console.WriteLine("Promedio: "+1.0*suma/n.Length);
            Console.WriteLine("Mayor: " + mayor);
            Console.WriteLine("Menor: " + menor);
        }
    }
}
