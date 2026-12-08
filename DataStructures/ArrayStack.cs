using System;

namespace TrafficSim.DataStructures
{
    /// <summary>
    /// Динамик массив дээр суурилсан LIFO стек.
    /// Массив дүүрэхэд багтаамжийг 2 дахин өсгөнө (amortized O(1) Push).
    ///
    ///   items: [a][b][c][ ][ ]      top = 3  (дараагийн чөлөөт нүд)
    ///                  ↑ Peek / Pop энд
    ///
    /// Ашиглагдах газар:
    ///   - Идэвхтэй ослуудын стек (AccidentManager) — "сүүлийн ослыг арилгах" нь Pop
    ///   - Граф дээрх замыг сэргээх (Graph.ShortestPath) — parent гинжийг урвуулах
    /// </summary>
    public class ArrayStack<T>
    {
        private T[] items;
        private int top;   // элементийн тоо = дараагийн Push хийх индекс

        public ArrayStack(int capacity = 4)
        {
            if (capacity < 1)
                capacity = 1;
            items = new T[capacity];
            top = 0;
        }

        public int Count { get { return top; } }

        public int Capacity { get { return items.Length; } }

        public bool IsEmpty { get { return top == 0; } }

        /// <summary>Оройд нэмнэ. Amortized O(1), массив дүүрсэн үед O(n) хуулалт.</summary>
        public void Push(T item)
        {
            if (top == items.Length)
                Grow();
            items[top] = item;
            top++;
        }

        // Дүүрсэн массивыг 2 дахин том массив руу хуулна. O(n)
        private void Grow()
        {
            T[] bigger = new T[items.Length * 2];
            for (int i = 0; i < top; i++)
                bigger[i] = items[i];
            items = bigger;
        }

        /// <summary>Оройн элементийг гаргана. O(1). Хоосон бол алдаа шиднэ.</summary>
        public T Pop()
        {
            if (top == 0)
                throw new InvalidOperationException("Стек хоосон байна.");
            top--;
            T value = items[top];
            items[top] = default(T);   // хуучин лавлагааг цэвэрлэнэ
            return value;
        }

        /// <summary>Алдаа шидэхгүй хувилбар. O(1)</summary>
        public bool TryPop(out T value)
        {
            if (top == 0)
            {
                value = default(T);
                return false;
            }
            value = Pop();
            return true;
        }

        /// <summary>Оройн элементийг гаргалгүй харна. O(1)</summary>
        public T Peek()
        {
            if (top == 0)
                throw new InvalidOperationException("Стек хоосон байна.");
            return items[top - 1];
        }

        /// <summary>
        /// Оройгоос хайна. Олдвол оройгоос хэдэд байгааг (1 = орой) буцаана, үгүй бол -1. O(n)
        /// </summary>
        public int Search(Predicate<T> match)
        {
            if (match == null)
                throw new ArgumentNullException(nameof(match));
            for (int i = top - 1; i >= 0; i--)
            {
                if (match(items[i]))
                    return top - i;
            }
            return -1;
        }

        /// <summary>Нөхцөл хангах элементийг оройгоос эхлэн хайж олно. O(n)</summary>
        public bool TryFind(Predicate<T> match, out T value)
        {
            if (match == null)
                throw new ArgumentNullException(nameof(match));
            for (int i = top - 1; i >= 0; i--)
            {
                if (match(items[i]))
                {
                    value = items[i];
                    return true;
                }
            }
            value = default(T);
            return false;
        }

        public void Clear()
        {
            for (int i = 0; i < top; i++)
                items[i] = default(T);
            top = 0;
        }

        /// <summary>Оройгоос ёроол руу массив болгоно. O(n)</summary>
        public T[] ToArray()
        {
            T[] result = new T[top];
            for (int i = 0; i < top; i++)
                result[i] = items[top - 1 - i];
            return result;
        }
    }
}
