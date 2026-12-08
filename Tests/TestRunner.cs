using System;
using TrafficSim.DataStructures;
using TrafficSim.Simulation;

namespace TrafficSim.Tests
{
    /// <summary>
    /// Гадны тестийн сан ашиглахгүй энгийн тест гүйгч.
    /// Ажиллуулах: dotnet run -- --test   эсвэл цэсний 12.
    /// </summary>
    public static class TestRunner
    {
        private static int passed;
        private static int failed;

        private static void Check(bool condition, string name)
        {
            if (condition)
            {
                passed++;
                Console.WriteLine("  [OK]   " + name);
            }
            else
            {
                failed++;
                Console.WriteLine("  [FAIL] " + name);
            }
        }

        private static bool Throws<TEx>(Action action) where TEx : Exception
        {
            try
            {
                action();
                return false;
            }
            catch (TEx)
            {
                return true;
            }
        }

        /// <summary>Бүх тестийг ажиллуулж, амжилтгүй тестийн тоог буцаана.</summary>
        public static int RunAll()
        {
            passed = 0;
            failed = 0;

            Console.WriteLine("=== LinkedQueue ===");
            QueueTests();
            Console.WriteLine("=== ArrayStack ===");
            StackTests();
            Console.WriteLine("=== Graph ===");
            GraphTests();
            Console.WriteLine("=== Гэрлэн дохио ба симуляц ===");
            SimulationTests();
            Console.WriteLine("=== Осол (№7) ===");
            AccidentTests();
            Console.WriteLine("=== Оргил ачаалал (№6) ===");
            PeakTests();
            Console.WriteLine("=== Ухаалаг гэрлэн дохио (№1) ===");
            SmartTests();

            Console.WriteLine();
            Console.WriteLine("Нийт: " + (passed + failed) + ", амжилттай: " + passed + ", амжилтгүй: " + failed);
            return failed;
        }

        // ------------------------------------------------------------
        private static void QueueTests()
        {
            LinkedQueue<int> q = new LinkedQueue<int>();
            Check(q.IsEmpty && q.Count == 0, "Шинэ дараалал хоосон");
            Check(Throws<InvalidOperationException>(() => q.Dequeue()), "Хоосон дарааллаас Dequeue → алдаа (хязгаар)");
            Check(Throws<InvalidOperationException>(() => q.Peek()), "Хоосон дарааллаас Peek → алдаа (хязгаар)");

            int dummy;
            Check(!q.TryDequeue(out dummy), "Хоосон дарааллаас TryDequeue → false");

            q.Enqueue(1); q.Enqueue(2); q.Enqueue(3);
            Check(q.Count == 3 && q.Peek() == 1, "Enqueue 1,2,3 → Count 3, Peek 1");
            Check(q.Dequeue() == 1 && q.Dequeue() == 2 && q.Dequeue() == 3, "FIFO дараалал хадгалагдана");
            Check(q.IsEmpty, "Бүгдийг гаргасны дараа хоосон");

            q.Enqueue(7);   // tail зөв цэвэрлэгдсэн эсэх
            Check(q.Count == 1 && q.Peek() == 7, "Хоосорсны дараа дахин Enqueue зөв ажиллана");

            q.Enqueue(8); q.Enqueue(9);
            Check(q.IndexOf(x => x == 9) == 2, "IndexOf олдох элемент");
            Check(q.IndexOf(x => x == 100) == -1 && !q.Contains(x => x == 100), "Байхгүй элемент хайх → -1 (хязгаар)");

            int[] arr = q.ToArray();
            Check(arr.Length == 3 && arr[0] == 7 && arr[2] == 9, "ToArray эхнээс төгсгөл рүү");

            LinkedQueue<int> big = new LinkedQueue<int>();
            for (int i = 0; i < 100000; i++) big.Enqueue(i);
            bool ok = true;
            for (int i = 0; i < 100000; i++) if (big.Dequeue() != i) ok = false;
            Check(ok && big.IsEmpty, "100000 элемент Enqueue/Dequeue");
        }

        // ------------------------------------------------------------
        private static void StackTests()
        {
            ArrayStack<int> s = new ArrayStack<int>(2);
            Check(s.IsEmpty, "Шинэ стек хоосон");
            Check(Throws<InvalidOperationException>(() => s.Pop()), "Хоосон стекээс Pop → алдаа (хязгаар)");
            Check(Throws<InvalidOperationException>(() => s.Peek()), "Хоосон стекээс Peek → алдаа (хязгаар)");

            s.Push(1); s.Push(2);
            Check(s.Count == 2 && s.Capacity == 2, "Багтаамж 2, 2 элемент → массив дүүрсэн");
            s.Push(3);   // дүүрсэн массив → Grow
            Check(s.Count == 3 && s.Capacity == 4 && s.Peek() == 3, "Дүүрсэн массивт Push → багтаамж 2 дахин өснө (хязгаар)");

            Check(s.Pop() == 3 && s.Pop() == 2 && s.Pop() == 1, "LIFO дараалал хадгалагдана");
            Check(s.IsEmpty, "Бүгдийг гаргасны дараа хоосон");

            s.Push(10); s.Push(20); s.Push(30);
            Check(s.Search(x => x == 30) == 1 && s.Search(x => x == 10) == 3, "Search оройгоос зай буцаана");
            Check(s.Search(x => x == 99) == -1, "Байхгүй элемент хайх → -1 (хязгаар)");

            int[] arr = s.ToArray();
            Check(arr.Length == 3 && arr[0] == 30 && arr[2] == 10, "ToArray оройгоос ёроол руу");

            ArrayStack<int> zero = new ArrayStack<int>(0);
            zero.Push(5);
            Check(zero.Peek() == 5, "Багтаамж 0 өгсөн ч ажиллана");
        }

        // ------------------------------------------------------------
        private static void GraphTests()
        {
            Graph g = new Graph(5);
            Check(g.AddEdge(0, 1) && g.AddEdge(1, 2) && g.AddEdge(2, 3), "Ирмэг нэмэх");
            Check(g.EdgeCount == 3 && g.HasEdge(1, 0), "Чиглэлгүй: 0-1 нэмэхэд 1-0 бас байна");
            Check(!g.AddEdge(0, 1) && !g.AddEdge(1, 0) && g.EdgeCount == 3, "Давхардсан ирмэг татгалзана (хязгаар)");
            Check(!g.AddEdge(0, 0), "Өөр лүүгээ гогцоо татгалзана");
            Check(!g.AddEdge(0, 99) && !g.HasEdge(0, 99), "Байхгүй орой → false (хязгаар)");

            int[] path = g.ShortestPath(0, 3);
            Check(path != null && path.Length == 4 && path[0] == 0 && path[3] == 3, "BFS зам 0→1→2→3");
            Check(g.ShortestPath(0, 4) == null, "Холбогдоогүй орой руу зам → null (хязгаар)");

            g.SetBlocked(1, 2, true);
            Check(g.IsBlocked(2, 1) && g.ShortestPath(0, 3) == null, "Хаалттай ирмэгийг алгасна");
            g.AddEdge(0, 4); g.AddEdge(4, 3);
            int[] detour = g.ShortestPath(0, 3);
            Check(detour != null && detour.Length == 3 && detour[1] == 4, "Хаалттай үед тойруу зам олно 0→4→3");
            g.SetBlocked(1, 2, false);
            Check(!g.IsBlocked(1, 2) && g.Degree(1, true) == 2, "Ирмэгийг дахин нээх");

            Check(g.RemoveEdge(0, 1) && !g.HasEdge(1, 0) && !g.RemoveEdge(0, 1), "Ирмэг устгах, байхгүйг устгах → false");

            int[] self = g.ShortestPath(2, 2);
            Check(self != null && self.Length == 1, "Өөр лүүгээ зам = [v]");
        }

        // ------------------------------------------------------------
        private static SimConfig DefaultConfig()
        {
            SimConfig c = new SimConfig();
            c.Seed = 42;
            for (int d = 0; d < Dir.Count; d++)
            {
                c.Probability[d] = 0.3;
                c.GreenTime[d] = 10;
            }
            c.YellowTime = 3;
            c.FlowPerStep = 2;
            return c;
        }

        private static bool SameResult(Simulator a, Simulator b)
        {
            for (int d = 0; d < Dir.Count; d++)
            {
                if (a.Stats.Passed[d] != b.Stats.Passed[d]) return false;
                if (a.Queues[d].Count != b.Queues[d].Count) return false;
                if (a.Stats.TotalWait[d] != b.Stats.TotalWait[d]) return false;
            }
            return true;
        }

        private static void SimulationTests()
        {
            // Гэрлийн мөчлөг: ногоон 10, шар 3
            TrafficLight light = new TrafficLight(new[] { 10, 10, 10, 10 }, 3, null);
            bool green10 = true;
            for (int i = 0; i < 10; i++)
            {
                light.Tick();
                if (light.GreenDirection != Dir.North) green10 = false;
            }
            Check(green10, "Хойд чиглэл яг 10 алхам ногоон");
            light.Tick(); light.Tick(); light.Tick();
            Check(light.State == LightState.Yellow && light.Current == Dir.North, "Дараа нь 3 алхам шар");
            light.Tick();
            Check(light.GreenDirection == Dir.East, "Шарын дараа Зүүн чиглэл ногоон");
            Check(light.ColorOf(Dir.North) == LightColor.Red, "Бусад чиглэл улаан");

            // Seed-ээр давтагдах үр дүн
            Simulator s1 = new Simulator(DefaultConfig());
            Simulator s2 = new Simulator(DefaultConfig());
            s1.Run(1000);
            s2.Run(1000);
            Check(SameResult(s1, s2), "Ижил seed=42 → 1000 алхмын үр дүн ижил");

            Simulator s3 = new Simulator(DefaultConfig());
            s3.Run(100);
            s3.Reset();
            s3.Run(1000);
            Check(SameResult(s1, s3), "Reset хийгээд дахин ажиллуулахад ижил үр дүн");

            // Машин алга болохгүй: ирсэн = нэвтэрсэн + хүлээж буй + хажуугаар гарсан
            Check(s1.Stats.TotalArrived() == s1.Stats.TotalPassed() + s1.TotalWaiting() + s1.Stats.SideExit,
                  "Машины тоо хадгалагдана (ирсэн = нэвтэрсэн + хүлээж буй)");

            // Гараар машин нэмэх
            SimConfig zero = DefaultConfig();
            for (int d = 0; d < Dir.Count; d++) zero.Probability[d] = 0.0;
            Simulator s4 = new Simulator(zero);
            s4.AddCar(Dir.South, Turn.Straight, true);
            s4.AddCar(Dir.South, Turn.Left, true);
            Check(s4.Queues[Dir.South].Count == 2 && s4.Stats.ManualAdded == 2, "Гараар 2 машин нэмэх");
            s4.Run(10);   // Хойд ногоон, Өмнөд улаан
            Check(s4.Queues[Dir.South].Count == 2, "Улаан гэрэлд машин нэвтрэхгүй");
            s4.Run(30);   // Өмнөд ногоон авна
            Check(s4.Queues[Dir.South].Count == 0 && s4.Stats.Passed[Dir.South] == 2, "Ногоон гэрэлд нэвтэрнэ");
        }

        // ------------------------------------------------------------
        private static void AccidentTests()
        {
            Simulator sim = new Simulator(DefaultConfig());
            sim.Run(20);
            int passedNorth = sim.Stats.Passed[Dir.North];
            string msg;
            Check(sim.CreateAccident(Dir.North, 0, out msg) && sim.Net.IsClosed(Dir.North), "Осол → Хойд зам граф дээр хаагдана");
            Check(!sim.CreateAccident(Dir.North, 0, out msg), "Хаалттай чиглэлд дахин осол → татгалзана");

            bool everGreen = false;
            for (int i = 0; i < 200; i++)
            {
                sim.StepOnce();
                if (sim.Light.GreenDirection == Dir.North) everGreen = true;
            }
            Check(!everGreen, "Хаалттай чиглэлд ногоон гэрэл өгөхгүй");
            Check(sim.Stats.Passed[Dir.North] == passedNorth, "Хаалттай чиглэлээс машин нэвтрэхгүй");
            Check(sim.Stats.Rerouted[Dir.North] > 0, "Хаалттай чиглэлд ирсэн машин хөрш чиглэл рүү шилжинэ");
            Check(sim.Light.EffectiveGreen(Dir.East) == 13, "Дахин зохицуулалт: бусдын ногоон 10 + 10/3 = 13");

            int[] route = sim.Net.RouteFromCenter(Dir.North);
            Check(route != null && route.Length == 3, "Хойд руу гарах зам тойруугаар (3 оройтой)");
            Check(sim.Stats.Detoured[Dir.North] > 0, "Хойд руу гарах машинууд тойруугаар явсан");

            Accident a = sim.ClearLastAccident();
            Check(a != null && a.Direction == Dir.North && !sim.Net.IsClosed(Dir.North), "Сүүлийн ослыг арилгахад зам нээгдэнэ");
            Check(sim.ClearLastAccident() == null, "Осол байхгүй үед арилгах → null (хязгаар)");

            // Хугацаатай осол
            Simulator t = new Simulator(DefaultConfig());
            t.CreateAccident(Dir.East, 5, out msg);
            t.Run(5);
            bool stillClosed = t.Net.IsClosed(Dir.East);
            t.Run(1);
            Check(stillClosed && !t.Net.IsClosed(Dir.East), "5 алхмын осол 6-р алхамд арилна");

            // Стекийн LIFO + дундаас хугацаа дууссаныг устгах
            Simulator u = new Simulator(DefaultConfig());
            u.CreateAccident(Dir.North, 0, out msg);
            u.CreateAccident(Dir.South, 3, out msg);
            u.CreateAccident(Dir.West, 0, out msg);
            Check(!u.CreateAccident(Dir.East, 0, out msg), "4 дэх чиглэлийг хаахыг татгалзана (дээд тал 3)");
            u.Run(4);   // Өмнөдийн осол дуусна (стекийн дунд байсан)
            Accident[] act = u.Accidents.ActiveAccidents();
            Check(act.Length == 2 && act[0].Direction == Dir.West && act[1].Direction == Dir.North,
                  "Стекийн дундах хугацаа дууссан осол устаж, дараалал хадгалагдана");
            Check(u.ClearLastAccident().Direction == Dir.West, "ClearLast нь хамгийн сүүлийн (Баруун) ослыг арилгана");

            Check(u.Stats.TotalArrived() == u.Stats.TotalPassed() + u.TotalWaiting() + u.Stats.SideExit,
                  "Ослын үед ч машины тоо хадгалагдана");
        }

        // ------------------------------------------------------------
        private static void SmartTests()
        {
            int[] q = { 0, 0, 0, 0 };   // туршилтын дарааллын уртууд
            TrafficLight light = new TrafficLight(new[] { 10, 10, 10, 10 }, 3, null);
            light.EnableSmart(d => q[d], 2, 5, 30);

            q[0] = 14;
            Check(light.SmartGreen(0) == 7, "14 машин, нэг алхамд 2 → ногоон 7");
            q[0] = 0;
            Check(light.SmartGreen(0) == 5, "Хоосон дараалал → хамгийн бага 5 (хязгаар)");
            q[0] = 1000;
            Check(light.SmartGreen(0) == 30, "Маш урт дараалал → хамгийн их 30 (хязгаар)");

            q[0] = 0; q[1] = 0; q[2] = 4; q[3] = 0;
            light.Reset();
            Check(light.GreenDirection == Dir.South, "Машингүй Хойд, Зүүнийг алгасаж Өмнөдөд ногоон өгнө");

            // Тэгш бус ачаалал: Хойд 0.5, бусад 0.05
            SimConfig fixedCfg = DefaultConfig();
            fixedCfg.Probability[Dir.North] = 0.5;
            for (int d = 1; d < Dir.Count; d++) fixedCfg.Probability[d] = 0.05;
            Simulator fixedSim = new Simulator(fixedCfg);
            fixedSim.Run(2000);

            SimConfig smartCfg = DefaultConfig();
            smartCfg.Probability[Dir.North] = 0.5;
            for (int d = 1; d < Dir.Count; d++) smartCfg.Probability[d] = 0.05;
            smartCfg.SmartLight = true;
            Simulator smartSim = new Simulator(smartCfg);
            smartSim.Run(2000);

            Check(smartSim.Stats.OverallAvgWait() < fixedSim.Stats.OverallAvgWait(),
                  "Тэгш бус ачаалалд ухаалаг гэрлийн дундаж хүлээлт тогтмолоос бага");
            Check(smartSim.Stats.TotalArrived() == smartSim.Stats.TotalPassed() + smartSim.TotalWaiting() + smartSim.Stats.SideExit,
                  "Ухаалаг горимд машины тоо хадгалагдана");

            // Осолтой хамт: хаалттай чиглэлд ногоон өгөхгүй
            SimConfig accCfg = DefaultConfig();
            accCfg.SmartLight = true;
            Simulator accSim = new Simulator(accCfg);
            string msg;
            accSim.CreateAccident(Dir.East, 0, out msg);
            bool eastGreen = false;
            for (int i = 0; i < 300; i++)
            {
                accSim.StepOnce();
                if (accSim.Light.GreenDirection == Dir.East) eastGreen = true;
            }
            Check(!eastGreen, "Ухаалаг горимд ч хаалттай чиглэлд ногоон өгөхгүй");
        }

        // ------------------------------------------------------------
        private static void PeakTests()
        {
            PeakProfile p = new PeakProfile();
            p.PeriodLength = 100;
            Check(p.PeriodOf(1) == 0 && p.PeriodOf(100) == 0, "1-100 алхам → Өглөө");
            Check(p.PeriodOf(101) == 1 && p.PeriodOf(201) == 2, "101 → Өдөр, 201 → Орой");
            Check(p.PeriodOf(301) == 0, "301 → дахин Өглөө");

            SimConfig c = DefaultConfig();
            c.Peak.Enabled = true;
            c.Peak.PeriodLength = 300;
            Simulator sim = new Simulator(c);
            Check(Math.Abs(sim.ArrivalProbability(Dir.North, 1) - 0.45) < 1e-9 &&
                  Math.Abs(sim.ArrivalProbability(Dir.North, 301) - 0.20) < 1e-9, "Үеэс хамаарч магадлал өөрчлөгдөнө");
            sim.Run(900);
            Check(sim.Stats.PeriodArrived[0] > sim.Stats.PeriodArrived[1], "Өглөөний ирэлт өдрийнхөөс их");
            Check(sim.Stats.PeriodArrived[0] + sim.Stats.PeriodArrived[1] + sim.Stats.PeriodArrived[2] == sim.Stats.TotalArrived(),
                  "Үеийн ирэлтийн нийлбэр = нийт ирэлт");
        }
    }
}
