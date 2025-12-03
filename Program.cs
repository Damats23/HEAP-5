using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HEAP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("                                          ПРОВЕРКА РЕАЛИЗАЦИИ КУЧИ");

            int[] arr = { 3, 1, 4, 1, 5, 9 };
            Heap<int> heap = new Heap<int>(arr);

            Console.WriteLine("Исходный массив:");
            foreach (int num in arr)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Исходная куча:");
            heap.Print();

            Console.WriteLine("\nМаксимум:");
            Console.WriteLine(heap.MaxNoDelete());

            Console.WriteLine("\nДобавили ключ:");
            heap.Insert(10);
            heap.Print();

            Console.WriteLine("\nУдалили максимум = " + heap.ExtractMax() + ":");
            heap.Print();

            Console.WriteLine("\nУвеличили ключ [2] до 8:");
            heap.ChangeKey(2, 8);
            heap.Print();

            Console.WriteLine("\nВторая куча:");
            Heap<int> heap2 = new Heap<int>(new int[] { 100, 20, 15 });
            heap2.Print();

            Console.WriteLine("\nСлияние двух куч:");
            Heap<int> merged = heap.Merge(heap2);
            merged.Print();

            Console.WriteLine("\nНажмите любую клавишу для выхода");
            Console.ReadLine();
        }
    }
}
