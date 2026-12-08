using TrafficSim.DataStructures;

namespace TrafficSim.Simulation
{
    /// <summary>
    /// Уулзварын замын сүлжээг граф хэлбэрээр загварчилна.
    ///
    ///                 [0 Хойд]
    ///               3 /  |1  \ 3
    ///   [3 Баруун] ---- (4 Уулзвар) ---- [1 Зүүн]
    ///               3 \  |1  / 3
    ///                 [2 Өмнөд]
    ///
    ///   - Уулзвар(4) ↔ зам(d): үндсэн зам, жин 1
    ///   - зам(d) ↔ зам(d+1): хажуугийн тойруу гудамж, жин 3
    ///
    /// Осол = Уулзвар ↔ зам(d) ирмэгийг хаах. Тойруу гудамжууд хэзээ ч хаагдахгүй,
    /// тиймээс хаалттай чиглэл рүү очих/тэндээс ирэх машин BFS-ээр тойруу замыг олно.
    /// </summary>
    public class RoadNetwork
    {
        public const int Center = 4;
        public const int MainWeight = 1;
        public const int SideWeight = 3;

        public Graph Graph { get; private set; }

        public RoadNetwork()
        {
            Graph = new Graph(Dir.Count + 1);
            for (int d = 0; d < Dir.Count; d++)
                Graph.SetName(d, Dir.Names[d] + " зам");
            Graph.SetName(Center, "Уулзвар");

            for (int d = 0; d < Dir.Count; d++)
                Graph.AddEdge(Center, d, MainWeight);
            for (int d = 0; d < Dir.Count; d++)
                Graph.AddEdge(d, (d + 1) % Dir.Count, SideWeight);
        }

        public bool IsClosed(int d)
        {
            return Graph.IsBlocked(Center, d);
        }

        public void Close(int d)
        {
            Graph.SetBlocked(Center, d, true);
        }

        public void Open(int d)
        {
            Graph.SetBlocked(Center, d, false);
        }

        /// <summary>Уулзвараас d зам руу гарах зам. Нээлттэй бол [4, d], хаалттай бол [4, x, d].</summary>
        public int[] RouteFromCenter(int d)
        {
            return Graph.ShortestPath(Center, d);
        }

        /// <summary>d замаас уулзвар руу орох зам.</summary>
        public int[] RouteToCenter(int d)
        {
            return Graph.ShortestPath(d, Center);
        }

        public string PathToString(int[] path)
        {
            if (path == null)
                return "(зам олдсонгүй)";
            string s = "";
            for (int i = 0; i < path.Length; i++)
            {
                if (i > 0)
                    s += " → ";
                s += Graph.GetName(path[i]);
            }
            return s;
        }
    }
}
