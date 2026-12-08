using System;

namespace TrafficSim.DataStructures
{
    /// <summary>
    /// Чиглэлгүй, жинтэй граф. Хөршийн жагсаалт (adjacency list)-ыг
    /// өөрийн холбоост жагсаалтаар (Edge.Next) хэрэгжүүлэв.
    ///
    ///   adj[0] → (3) → (1) → (4)
    ///   adj[1] → (2) → (0) → (4)
    ///   ...
    ///
    /// Ирмэг бүр "Blocked" тэмдэгтэй. Осол гарахад тухайн замын ирмэгийг
    /// устгахгүйгээр түр хаана (Blocked = true), осол арилахад буцааж нээнэ.
    /// ShortestPath нь хаалттай ирмэгийг алгасч BFS хийнэ.
    /// </summary>
    public class Graph
    {
        public sealed class Edge
        {
            public int To;          // хаашаа
            public int Weight;      // жин (замын урт/зардал) — мэдээллийн зорилгоор
            public bool Blocked;    // осол гарч хаагдсан эсэх
            public Edge Next;       // тухайн оройн дараагийн ирмэг
        }

        private readonly Edge[] adj;      // adj[v] = v оройн ирмэгүүдийн жагсаалтын эхлэл
        private readonly string[] names;  // оройн нэрс (хэвлэхэд)
        private int edgeCount;            // чиглэлгүй ирмэгийн тоо

        public Graph(int vertexCount)
        {
            if (vertexCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(vertexCount));
            adj = new Edge[vertexCount];
            names = new string[vertexCount];
            for (int i = 0; i < vertexCount; i++)
                names[i] = "V" + i;
        }

        public int VertexCount { get { return adj.Length; } }

        public int EdgeCount { get { return edgeCount; } }

        public bool IsValid(int v)
        {
            return v >= 0 && v < adj.Length;
        }

        private void CheckVertex(int v)
        {
            if (!IsValid(v))
                throw new ArgumentOutOfRangeException(nameof(v), "Байхгүй орой: " + v);
        }

        public void SetName(int v, string name)
        {
            CheckVertex(v);
            names[v] = name;
        }

        public string GetName(int v)
        {
            CheckVertex(v);
            return names[v];
        }

        // u-ийн жагсаалтаас v руу очих ирмэгийг хайна. O(deg(u))
        private Edge FindEdge(int u, int v)
        {
            for (Edge e = adj[u]; e != null; e = e.Next)
            {
                if (e.To == v)
                    return e;
            }
            return null;
        }

        /// <summary>
        /// Чиглэлгүй ирмэг нэмнэ. Буруу орой, өөр лүүгээ гогцоо, давхардсан ирмэг бол false.
        /// O(deg(u)) — давхардал шалгах; оруулах нь O(1) (жагсаалтын эхэнд).
        /// </summary>
        public bool AddEdge(int u, int v, int weight = 1)
        {
            if (!IsValid(u) || !IsValid(v) || u == v)
                return false;
            if (FindEdge(u, v) != null)
                return false;   // давхардсан түлхүүр (ирмэг)

            adj[u] = new Edge { To = v, Weight = weight, Next = adj[u] };
            adj[v] = new Edge { To = u, Weight = weight, Next = adj[v] };
            edgeCount++;
            return true;
        }

        /// <summary>Ирмэгийг бүр мөсөн устгана. O(deg(u) + deg(v))</summary>
        public bool RemoveEdge(int u, int v)
        {
            if (!IsValid(u) || !IsValid(v))
                return false;
            if (!RemoveHalf(u, v))
                return false;
            RemoveHalf(v, u);
            edgeCount--;
            return true;
        }

        // u-ийн жагсаалтаас v руу очих зангилааг салгана
        private bool RemoveHalf(int u, int v)
        {
            Edge prev = null;
            for (Edge e = adj[u]; e != null; prev = e, e = e.Next)
            {
                if (e.To != v)
                    continue;
                if (prev == null)
                    adj[u] = e.Next;
                else
                    prev.Next = e.Next;
                return true;
            }
            return false;
        }

        /// <summary>Ирмэг байгаа эсэх (хаалттай ч байсан). O(deg(u))</summary>
        public bool HasEdge(int u, int v)
        {
            return IsValid(u) && IsValid(v) && FindEdge(u, v) != null;
        }

        /// <summary>Ирмэгийг хоёр талаас нь хаах/нээх. Ирмэг байхгүй бол false. O(deg(u) + deg(v))</summary>
        public bool SetBlocked(int u, int v, bool blocked)
        {
            if (!IsValid(u) || !IsValid(v))
                return false;
            Edge a = FindEdge(u, v);
            Edge b = FindEdge(v, u);
            if (a == null || b == null)
                return false;
            a.Blocked = blocked;
            b.Blocked = blocked;
            return true;
        }

        /// <summary>Ирмэг хаалттай эсэх. O(deg(u))</summary>
        public bool IsBlocked(int u, int v)
        {
            if (!IsValid(u) || !IsValid(v))
                return false;
            Edge e = FindEdge(u, v);
            return e != null && e.Blocked;
        }

        /// <summary>v оройн ирмэгүүдийг гүйлгэх эхлэл (e = FirstEdge(v); e != null; e = e.Next)</summary>
        public Edge FirstEdge(int v)
        {
            CheckVertex(v);
            return adj[v];
        }

        /// <summary>Оройн зэрэг. openOnly = true бол зөвхөн нээлттэй ирмэгийг тоолно. O(deg(v))</summary>
        public int Degree(int v, bool openOnly)
        {
            CheckVertex(v);
            int d = 0;
            for (Edge e = adj[v]; e != null; e = e.Next)
            {
                if (!openOnly || !e.Blocked)
                    d++;
            }
            return d;
        }

        /// <summary>
        /// from → to хамгийн цөөн ирмэгтэй замыг BFS-ээр олно. Хаалттай ирмэгийг алгасна.
        /// Олдохгүй бол null. Замыг [from, ..., to] массиваар буцаана.
        ///   - BFS-д өөрийн LinkedQueue ашиглана
        ///   - parent[] гинжийг to → from чиглэлд явж Stack-д хийгээд, Pop хийж
        ///     from → to дараалалд оруулна
        /// O(V + E)
        /// </summary>
        public int[] ShortestPath(int from, int to)
        {
            if (!IsValid(from) || !IsValid(to))
                return null;

            int n = adj.Length;
            bool[] visited = new bool[n];
            int[] parent = new int[n];
            for (int i = 0; i < n; i++)
                parent[i] = -1;

            LinkedQueue<int> queue = new LinkedQueue<int>();
            visited[from] = true;
            queue.Enqueue(from);

            while (!queue.IsEmpty)
            {
                int u = queue.Dequeue();
                if (u == to)
                    break;
                for (Edge e = adj[u]; e != null; e = e.Next)
                {
                    if (e.Blocked || visited[e.To])
                        continue;
                    visited[e.To] = true;
                    parent[e.To] = u;
                    queue.Enqueue(e.To);
                }
            }

            if (!visited[to])
                return null;

            ArrayStack<int> stack = new ArrayStack<int>();
            for (int v = to; v != -1; v = parent[v])
                stack.Push(v);

            int[] path = new int[stack.Count];
            int k = 0;
            while (!stack.IsEmpty)
                path[k++] = stack.Pop();
            return path;
        }

        public bool IsReachable(int from, int to)
        {
            return ShortestPath(from, to) != null;
        }
    }
}
