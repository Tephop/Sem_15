using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejer_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Arreglo de 3 filas y 4 columnas
            int[,] n = new int[3, 4];
            Random rnd=new Random();
            //Llamamos el arreglo con aleatorios de 0 a 20
            for (int fila = 0; fila < n.GetLength(0); fila++)
            {
                //Recorre las columnas por cada fila
                for (int columna = 0; columna < n.GetLength(1); columna++)
                {
                    n[fila, columna] = rnd.Next(0,21);
                }
            }
            for (int fila = 0; fila < n.GetLength(0); fila++)
            {
                //Recorre las columnas por cada fila
                for (int columna = 0; columna < n.GetLength(1); columna++)
                {
                    Console.Write(n[fila,columna]+"\t");
                }
                Console.WriteLine();
            }
            //Mostrar la cantidad de aprobados y desaprobados
            for (int fila = 0; fila < n.GetLength(0); fila++)
            {
                int aprobados = 0, desaprobados = 0;
                //Recorre las columnas por cada fila
                for (int columna = 0; columna < n.GetLength(1); columna++)
                {
                    if (n[fila,columna]>=11.5)
                        aprobados++;

                    else
                        desaprobados++;
                }
                Console.WriteLine("Aprobados fila " + fila + ": " + aprobados);
                Console.WriteLine("Desaprobados fila " + fila + ": " + desaprobados);
            }
        }
            
    }
}
