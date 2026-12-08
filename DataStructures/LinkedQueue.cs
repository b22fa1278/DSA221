using System;

namespace TrafficSim.DataStructures
{
    /// <summary>
    /// Холбоост жагсаалт (linked list) дээр суурилсан FIFO дараалал.
    /// B хувилбарын шаардлагаар Queue-г linked list-ээр хэрэгжүүлэв.
    ///
    ///   head → [A] → [B] → [C] ← tail
    ///   Dequeue нь head-ээс авна, Enqueue нь tail-ийн ард залгана.
    ///
    /// Ашиглагдах газар:
    ///   - Чиглэл бүрийн хүлээж буй машины дараалал (Simulator.Queues)
    ///   - Граф дээрх BFS хайлт (Graph.ShortestPath)
    /// </summary>
    public class LinkedQueue<T>
    {
        // Жагсаалтын нэг зангилаа: утга + дараагийн зангилааны заагч
        private sealed class Node
        {
            public readonly T Value;
            public Node Next;

            public Node(T value)
            {
                Value = value;
            }
        }

        private Node head;   // хамгийн түрүүнд ирсэн элемент (дараа нь гарна)
        private Node tail;   // хамгийн сүүлд ирсэн элемент
        private int count;   // элементийн тоо — Count-ыг O(1)-д буцаахын тулд хадгална

        public int Count { get { return count; } }

        public bool IsEmpty { get { return count == 0; } }

        /// <summary>Дарааллын төгсгөлд нэмнэ. O(1)</summary>
        public void Enqueue(T item)
        {
            Node node = new Node(item);
            if (tail == null)
            {
                // хоосон дараалал: шинэ зангилаа нь head ба tail аль аль нь
                head = node;
                tail = node;
            }
            else
            {
                tail.Next = node;
                tail = node;
            }
            count++;
        }

        /// <summary>Эхний элементийг гаргаж буцаана. O(1). Хоосон бол алдаа шиднэ.</summary>
        public T Dequeue()
        {
            if (head == null)
                throw new InvalidOperationException("Дараалал хоосон байна.");

            T value = head.Value;
            head = head.Next;
            if (head == null)
                tail = null;      // сүүлийн элемент гарсан бол tail-ийг бас цэвэрлэнэ
            count--;
            return value;
        }

        /// <summary>Алдаа шидэхгүй хувилбар. O(1)</summary>
        public bool TryDequeue(out T value)
        {
            if (head == null)
            {
                value = default(T);
                return false;
            }
            value = Dequeue();
            return true;
        }

        /// <summary>Эхний элементийг гаргалгүйгээр харна. O(1)</summary>
        public T Peek()
        {
            if (head == null)
                throw new InvalidOperationException("Дараалал хоосон байна.");
            return head.Value;
        }

        /// <summary>Нөхцөл хангах эхний элементийн байрлал (0-ээс). Олдохгүй бол -1. O(n)</summary>
        public int IndexOf(Predicate<T> match)
        {
            if (match == null)
                throw new ArgumentNullException(nameof(match));

            int index = 0;
            for (Node cur = head; cur != null; cur = cur.Next, index++)
            {
                if (match(cur.Value))
                    return index;
            }
            return -1;
        }

        /// <summary>Нөхцөл хангах элемент байгаа эсэх. O(n)</summary>
        public bool Contains(Predicate<T> match)
        {
            return IndexOf(match) >= 0;
        }

        /// <summary>Нөхцөл хангах эхний элементийг хайж олно. O(n)</summary>
        public bool TryFind(Predicate<T> match, out T value)
        {
            if (match == null)
                throw new ArgumentNullException(nameof(match));

            for (Node cur = head; cur != null; cur = cur.Next)
            {
                if (match(cur.Value))
                {
                    value = cur.Value;
                    return true;
                }
            }
            value = default(T);
            return false;
        }

        /// <summary>Бүх элементийг устгана. O(1) (зангилаануудыг GC цэвэрлэнэ)</summary>
        public void Clear()
        {
            head = null;
            tail = null;
            count = 0;
        }

        /// <summary>Эхнээс нь төгсгөл хүртэл массив болгоно. O(n)</summary>
        public T[] ToArray()
        {
            T[] result = new T[count];
            int i = 0;
            for (Node cur = head; cur != null; cur = cur.Next)
                result[i++] = cur.Value;
            return result;
        }
    }
}
