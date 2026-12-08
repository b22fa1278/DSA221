using System;
using System.Globalization;
using TrafficSim.DataStructures;
using TrafficSim.Simulation;

namespace TrafficSim.UI
{
    /// <summary>Console дээр төлөв, статистик, графыг хэвлэх</summary>
    public static class Renderer
    {
        public static string F(double x)
        {
            return x.ToString("0.00", CultureInfo.InvariantCulture);
        }

        public static string ColorName(LightColor c)
        {
            switch (c)
            {
                case LightColor.Green: return "НОГООН";
                case LightColor.Yellow: return "ШАР";
                case LightColor.Closed: return "ХААЛТТАЙ";
                default: return "УЛААН";
            }
        }

        private static string Bar(int n)
        {
            const int max = 30;
            if (n <= max)
                return new string('#', n);
            return new string('#', max) + "+";
        }

        public static void PrintState(Simulator sim)
        {
            TrafficLight light = sim.Light;
            string lightText;
            if (light.State == LightState.AllRed)
                lightText = "бүх чиглэл УЛААН";
            else
                lightText = Dir.Names[light.Current] + " " + (light.State == LightState.Green ? "НОГООН" : "ШАР")
                            + " (үлдсэн " + light.Remaining + ")";

            string header = "=== Алхам " + sim.Step + " | Гэрэл: " + lightText;
            if (sim.Light.SmartMode)
                header += " | Ухаалаг";
            if (sim.Config.Peak.Enabled)
                header += " | Үе: " + PeakProfile.PeriodNames[sim.CurrentPeriod];
            Console.WriteLine(header + " ===");

            Console.WriteLine("Чиглэл    Гэрэл      Хүлээж  Нэвтэрсэн  Дунд.хүлээлт  Дараалал");
            for (int d = 0; d < Dir.Count; d++)
            {
                LinkedQueue<Car> q = sim.Queues[d];
                Console.WriteLine(
                    Dir.Names[d].PadRight(10) +
                    ColorName(light.ColorOf(d)).PadRight(10) +
                    q.Count.ToString().PadLeft(7) +
                    sim.Stats.Passed[d].ToString().PadLeft(11) +
                    F(sim.Stats.AvgWait(d)).PadLeft(14) + "  " +
                    Bar(q.Count));
            }

            Console.WriteLine("Нийт: ирсэн " + sim.Stats.TotalArrived() +
                              " | нэвтэрсэн " + sim.Stats.TotalPassed() +
                              " | хүлээж буй " + sim.TotalWaiting() +
                              (sim.Stats.SideExit > 0 ? " | хажуу гудамжаар гарсан " + sim.Stats.SideExit : ""));

            Accident[] acc = sim.Accidents.ActiveAccidents();
            for (int i = 0; i < acc.Length; i++)
            {
                int r = acc[i].RemainingAfter(sim.Step);
                Console.WriteLine("  ! " + acc[i] + (r >= 0 ? " — " + r + " алхам үлдсэн" : ""));
            }
        }

        public static void PrintStatistics(Simulator sim)
        {
            Statistics s = sim.Stats;
            Console.WriteLine();
            Console.WriteLine("--- Статистик (" + s.Steps + " алхам) ---");
            Console.WriteLine("Чиглэл    Ирсэн  Нэвтэрсэн  Хүлээж  Дунд.хүлээлт  Макс.дараалал  Дунд.дараалал  Шилжсэн  Тойруугаар  Хаалттай");
            for (int d = 0; d < Dir.Count; d++)
            {
                Console.WriteLine(
                    Dir.Names[d].PadRight(10) +
                    s.Arrived[d].ToString().PadLeft(5) +
                    s.Passed[d].ToString().PadLeft(11) +
                    sim.Queues[d].Count.ToString().PadLeft(8) +
                    F(s.AvgWait(d)).PadLeft(14) +
                    s.MaxQueue[d].ToString().PadLeft(15) +
                    F(s.AvgQueue(d)).PadLeft(15) +
                    s.Rerouted[d].ToString().PadLeft(9) +
                    s.Detoured[d].ToString().PadLeft(12) +
                    s.ClosedSteps[d].ToString().PadLeft(10));
            }
            Console.WriteLine("Дундаж хүлээлт (нийт): " + F(s.OverallAvgWait()) + " алхам, хамгийн урт хүлээлт: " + s.MaxWait);
            Console.WriteLine("Хамгийн ачаалалтай чиглэл: " + Dir.Names[s.BusiestDirection()]);
            Console.WriteLine("Гараар нэмсэн: " + s.ManualAdded + ", хажуу гудамжаар шууд гарсан: " + s.SideExit);
            Console.WriteLine("Осол: нийт " + sim.Accidents.TotalCreated + ", идэвхтэй " + sim.Accidents.ActiveCount);
            Console.WriteLine("  Шилжсэн = осолоор хаагдсан чиглэлд ирээд хөрш чиглэлийн дараалалд орсон машин");
            Console.WriteLine("  Тойруугаар = гарах зам нь хаалттай байсан тул хажуу гудамжаар гарсан машин");

            if (sim.Config.Peak.Enabled)
            {
                Console.WriteLine();
                Console.WriteLine("--- Оргил ачаалал: үеээр (үе бүр " + sim.Config.Peak.PeriodLength + " алхам) ---");
                Console.WriteLine("Үе       Ирсэн  Нэвтэрсэн  Дунд.хүлээлт");
                for (int p = 0; p < PeakProfile.PeriodCount; p++)
                {
                    Console.WriteLine(
                        PeakProfile.PeriodNames[p].PadRight(8) +
                        s.PeriodArrived[p].ToString().PadLeft(6) +
                        s.PeriodPassed[p].ToString().PadLeft(11) +
                        F(s.PeriodAvgWait(p)).PadLeft(14));
                }
            }
        }

        public static void PrintGraph(Simulator sim)
        {
            RoadNetwork net = sim.Net;
            Graph g = net.Graph;
            Console.WriteLine("--- Замын граф (" + g.VertexCount + " орой, " + g.EdgeCount + " ирмэг) ---");
            for (int v = 0; v < g.VertexCount; v++)
            {
                string line = g.GetName(v).PadRight(12) + ": ";
                for (Graph.Edge e = g.FirstEdge(v); e != null; e = e.Next)
                {
                    line += g.GetName(e.To) + "(жин " + e.Weight + (e.Blocked ? ", ХААЛТТАЙ" : "") + ")  ";
                }
                Console.WriteLine(line);
            }
            Console.WriteLine();
            Console.WriteLine("Маршрутууд (BFS, хаалттай ирмэгийг алгасна):");
            for (int d = 0; d < Dir.Count; d++)
            {
                Console.WriteLine("  Орох  " + Dir.Names[d].PadRight(7) + ": " + net.PathToString(net.RouteToCenter(d)));
                Console.WriteLine("  Гарах " + Dir.Names[d].PadRight(7) + ": " + net.PathToString(net.RouteFromCenter(d)));
            }
            Console.WriteLine();
            Console.Write("Ногоон хугацаа (дахин зохицуулсан): ");
            for (int d = 0; d < Dir.Count; d++)
            {
                if (net.IsClosed(d))
                    Console.Write(Dir.Names[d] + "=хаалттай  ");
                else
                    Console.Write(Dir.Names[d] + "=" + sim.Light.EffectiveGreen(d) + "  ");
            }
            Console.WriteLine();
        }
    }
}
