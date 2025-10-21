using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projFilas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int> filaInt = new Queue<int>();

            filaInt.Enqueue(10);
            filaInt.Enqueue(20);
            filaInt.Enqueue(30);
            filaInt.Enqueue(40);
            mostrarFila(filaInt);
            Console.WriteLine("Primeiro da fila: {0}", filaInt.Peek());
            Console.WriteLine("Primeiro da fila: {0}", filaInt.First());
            Console.WriteLine("Último da fila: {0}", filaInt.Last());
            Console.WriteLine("Elemento na 2ª posição: {0}", filaInt.ElementAt(1));
            Console.WriteLine("Desenfileirou: {0}", filaInt.Dequeue());
            Console.WriteLine("Desenfileirou: {0}", filaInt.Dequeue());
            mostrarFila(filaInt);
            Console.WriteLine("Desenfileirou: {0}", filaInt.Dequeue());
            Console.WriteLine("Desenfileirou: {0}", filaInt.Dequeue());
            mostrarFila(filaInt);
        }

        static void mostrarFila(Queue<int> fi)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine("Qtde: {0}", fi.Count);
            Console.WriteLine("-------------------------");
            foreach (int i in fi)
            {
                Console.WriteLine("Item: {0}", i);
            }
            Console.WriteLine("-------------------------");
        }


    }
}
