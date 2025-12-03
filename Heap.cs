using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HEAP
{
    public class Heap<T> where T : IComparable<T>
    {
        private List<T> elem;
        public Heap()
        {
            elem = new List<T>();
        }

        /*public Heap(T[] array)
        {
            elem = new List<T>(array);
        }*/

        public int CountElem
        {
            get { return elem.Count; }
        }
        public bool IsEmpty
        {
            get { return elem.Count == 0; }
        }
        private void Swap(int i, int j)
        {
            T temp = elem[i];
            elem[i] = elem[j];
            elem[j] = temp;
        }
        private int ParentIndex(int index)
        {
            return (index - 1) / 2;
        }
        private int LeftChildIndex(int index)
        {
            return 2 * index + 1;
        }
        private int RightChildIndex(int index)
        {
            return 2 * index + 2;
        }

        private bool HasParent(int index)
        {
            return index > 0;
        }
        private bool HasLeftChild(int index)
        {
            return LeftChildIndex(index) < elem.Count;
        }
        private bool HasRightChild(int index)
        {
            return RightChildIndex(index) < elem.Count;
        }

        //см. детей
        private void HeapifyDown(int index)
        {
            int current = index;

            while (HasLeftChild(current))
            {
                int largestChildIndex = LeftChildIndex(current);

                if (HasRightChild(current))
                {
                    int rightIndex = RightChildIndex(current);
                    if (elem[rightIndex].CompareTo(elem[largestChildIndex]) > 0)
                    {
                        largestChildIndex = rightIndex;
                    }
                }

                if (elem[current].CompareTo(elem[largestChildIndex]) >= 0)
                {
                    break;
                }

                Swap(current, largestChildIndex);
                current = largestChildIndex;
            }
        }
        //см. родителя и ребенка
        private void HeapifyUp(int index)
        {
            int current = index;

            while (HasParent(current))
            {
                int parentIndex = ParentIndex(current);

                if (elem[current].CompareTo(elem[parentIndex]) <= 0)
                {
                    break;
                }

                Swap(current, parentIndex);
                current = parentIndex;
            }
        }

        private void BuildHeap()
        {
            for (int i = elem.Count / 2 - 1; i >= 0; i--)
            {
                HeapifyDown(i);
            }
        }
        // пункт 1
        public Heap(T[] array)
        {
            elem = new List<T>(array);
            BuildHeap();
        }
        // пункт 2
        public T MaxNoDelete()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Ошибка: Куча пуста");
            }
            return elem[0];
        }
        // пункт 3
        public T ExtractMax()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Ошибка: Куча пуста");
            }

            T max = elem[0];
            elem[0] = elem[elem.Count - 1];
            elem.RemoveAt(elem.Count - 1);

            if (!IsEmpty)
            {
                HeapifyDown(0);
            }
            return max;
        }
        // пункт 4
        public void ChangeKey(int index, T newValue)
        {
            if (index < 0 || index >= elem.Count)
            {
                throw new ArgumentOutOfRangeException("Ошибка: Неверный индекс");
            }
            if (newValue.CompareTo(elem[index]) < 0)
            {
                throw new ArgumentException("Ошибка: Значение меньше текущего");
            }
            elem[index] = newValue;
            HeapifyUp(index);
        }
        // пункт 5
        public void Insert(T item)
        {
            elem.Add(item);
            HeapifyUp(elem.Count - 1);
        }
        // пункт 6
        public Heap<T> Merge(Heap<T> otherHeap)
        {
            if (otherHeap == null)
            {
                throw new ArgumentNullException("Ошибка: Другая куча пуста");
            }

            List<T> allElements = new List<T>(this.elem);
            allElements.AddRange(otherHeap.elem);

            Heap<T> resultHeap = new Heap<T>();
            resultHeap.elem = allElements;
            resultHeap.BuildHeap();

            return resultHeap;
        }
        public void Print()
        {
            for (int i = 0; i < elem.Count; i++)
            {
                Console.Write(elem[i] + " ");
            }
            Console.WriteLine();
        }
        public T GetElement(int index)
        {
            if (index < 0 || index >= elem.Count)
            {
                throw new ArgumentOutOfRangeException("Ошибка: Неверный индекс");
            }
            return elem[index];
        }

    }
}
