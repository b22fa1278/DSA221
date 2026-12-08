using System;
using TrafficSim.DataStructures;

namespace TrafficSim.Simulation
{
    /// <summary>
    /// Симуляцын гол хөдөлгүүр. Бодит цаг биш, АЛХМААР явна (1 алхам = 1 секунд).
    /// Алхам бүрт:
    ///   0. Хугацаа нь дууссан ослыг арилгана (№7)
    ///   1. Чиглэл бүрт шинэ машин ирэх эсэхийг шийдэж дараалалд нэмнэ
    ///   2. Гэрлэн дохионы хугацааг 1-ээр хасна, дууссан бол дараагийн төлөв
    ///   3. Ногоон чиглэлийн дарааллаас машин гаргаж нэвтрүүлнэ
    ///   4. Статистик шинэчилнэ
    /// </summary>
    public class Simulator
    {
        public SimConfig Config { get; private set; }
        public LinkedQueue<Car>[] Queues { get; private set; }
        public RoadNetwork Net { get; private set; }
        public TrafficLight Light { get; private set; }
        public AccidentManager Accidents { get; private set; }
        public Statistics Stats { get; private set; }
        public int Step { get; private set; }

        private Random rnd;
        private int nextCarId;

        public Simulator(SimConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));
            Config = config;
            Reset();
        }

        /// <summary>Дахин эхлүүлэх: ижил seed, ижил тохиргоо → ижил үр дүн.</summary>
        public void Reset()
        {
            rnd = new Random(Config.Seed);
            Step = 0;
            nextCarId = 1;

            Queues = new LinkedQueue<Car>[Dir.Count];
            for (int d = 0; d < Dir.Count; d++)
                Queues[d] = new LinkedQueue<Car>();

            Net = new RoadNetwork();
            Light = new TrafficLight(Config.GreenTime, Config.YellowTime, Net.IsClosed);
            if (Config.SmartLight)
                Light.EnableSmart(d => Queues[d].Count, Config.FlowPerStep, Config.SmartMinGreen, Config.SmartMaxGreen);
            Accidents = new AccidentManager(Net, Light);
            Stats = new Statistics();
        }

        public int CurrentPeriod
        {
            get { return Config.Peak.PeriodOf(Step < 1 ? 1 : Step); }
        }

        /// <summary>Тухайн алхамд d чиглэлд машин ирэх магадлал (оргил ачаалал асаалттай бол үеэс хамаарна)</summary>
        public double ArrivalProbability(int d, int step)
        {
            if (Config.Peak.Enabled)
                return Config.Peak.Prob[Config.Peak.PeriodOf(step), d];
            return Config.Probability[d];
        }

        public void Run(int steps)
        {
            for (int i = 0; i < steps; i++)
                StepOnce();
        }

        public void StepOnce()
        {
            Step++;
            int t = Step;

            // 0. Ослын хугацаа
            Accidents.ClearExpired(t);

            // 1. Машин ирэх. Санамсаргүй тоог ҮРГЭЛЖ 4 удаа авна → осол гарсан эсэхээс
            //    үл хамааран ирэлтийн дараалал seed-ээр тодорхой байна.
            for (int d = 0; d < Dir.Count; d++)
            {
                if (rnd.NextDouble() < ArrivalProbability(d, t))
                {
                    Turn turn = (Turn)rnd.Next(3);
                    AddCar(d, turn, false);
                }
            }

            // 2. Гэрлэн дохио
            Light.Tick();

            // 3. Нэвтрүүлэх
            PassCars(Light.GreenDirection);

            // 4. Статистик
            Stats.Update(t, Queues, Net);
        }

        /// <summary>
        /// Машин нэмэх (санамсаргүй ирэлт ба гараар нэмэх хоёулаа үүгээр).
        /// Ирсэн чиглэл нь осолоор хаалттай бол машиныг хөрш чиглэлийн дараалалд шилжүүлнэ.
        /// </summary>
        public Car AddCar(int origin, Turn turn, bool manual)
        {
            if (!Dir.IsValid(origin))
                throw new ArgumentOutOfRangeException(nameof(origin));

            Car car = new Car(nextCarId++, origin, turn, Step, Config.Peak.PeriodOf(Step));
            car.Manual = manual;
            Stats.RecordArrival(car);

            int queueDir = origin;
            if (Net.IsClosed(origin))
            {
                int alt = ChooseDetourQueue(origin);
                if (alt >= 0)
                {
                    car.Rerouted = true;
                    Stats.Rerouted[origin]++;
                    if (alt == car.Destination)
                    {
                        // Зорьсон чиглэл нь яг хөрш зам → хажуугийн гудамжаар шууд хүрнэ,
                        // уулзвар дайрах шаардлагагүй.
                        car.QueueDirection = -1;
                        Stats.SideExit++;
                        return car;
                    }
                    queueDir = alt;
                }
                // alt < 0: уулзвар руу орох зам огт алга → өөрийн (хаалттай) дараалалд хүлээнэ
            }

            car.QueueDirection = queueDir;
            Queues[queueDir].Enqueue(car);
            return car;
        }

        /// <summary>
        /// Хаалттай d чиглэлд ирсэн машиныг аль дараалалд шилжүүлэхийг граф-аар шийднэ.
        /// d оройн нээлттэй тойруу ирмэгээр холбогдсон, өөрөө нээлттэй хөрш чиглэлүүдээс
        /// дараалал нь хамгийн богинохыг сонгоно (ачааллыг тэнцвэржүүлэх).
        /// Хоёр хөрш хоёулаа хаалттай бол BFS-ээр уулзвар хүрэх замын сүүлийн замыг авна.
        /// </summary>
        public int ChooseDetourQueue(int d)
        {
            int best = -1;
            for (Graph.Edge e = Net.Graph.FirstEdge(d); e != null; e = e.Next)
            {
                if (e.Blocked || e.To == RoadNetwork.Center)
                    continue;
                int n = e.To;
                if (Net.IsClosed(n))
                    continue;
                if (best == -1 || Queues[n].Count < Queues[best].Count)
                    best = n;
            }

            if (best == -1)
            {
                int[] path = Net.RouteToCenter(d);       // жишээ: [0, 3, 2, 4]
                if (path != null && path.Length >= 3)
                    best = path[path.Length - 2];        // уулзварын өмнөх зам
            }
            return best;
        }

        /// <summary>Ногоон чиглэлийн дарааллаас FlowPerStep хүртэл машин нэвтрүүлнэ.</summary>
        private void PassCars(int green)
        {
            if (green < 0 || Net.IsClosed(green))
                return;

            for (int k = 0; k < Config.FlowPerStep; k++)
            {
                LinkedQueue<Car> q = Queues[green];
                if (q.IsEmpty)
                    break;

                Car car = q.Peek();
                int[] route = Net.RouteFromCenter(car.Destination);
                if (route == null)
                    break;   // гарах зам алга → урд машин хөдлөхгүй, ард нь хүлээнэ

                q.Dequeue();
                if (route.Length > 2)
                {
                    // [Уулзвар, x, зорьсон зам] — гарах зам хаалттай тул тойруугаар
                    car.Detoured = true;
                    Stats.Detoured[car.Destination]++;
                }
                Stats.RecordPass(car, Step);
            }
        }

        public bool CreateAccident(int dir, int duration, out string message)
        {
            return Accidents.Create(dir, Step, duration, out message);
        }

        public Accident ClearLastAccident()
        {
            return Accidents.ClearLast();
        }

        public int TotalWaiting()
        {
            int s = 0;
            for (int d = 0; d < Dir.Count; d++)
                s += Queues[d].Count;
            return s;
        }

        /// <summary>Машиныг ID-аар бүх дарааллаас хайна. O(n)</summary>
        public bool FindCar(int id, out int direction, out int position, out Car car)
        {
            for (int d = 0; d < Dir.Count; d++)
            {
                int idx = Queues[d].IndexOf(c => c.Id == id);
                if (idx >= 0)
                {
                    direction = d;
                    position = idx;
                    Queues[d].TryFind(c => c.Id == id, out car);
                    return true;
                }
            }
            direction = -1;
            position = -1;
            car = null;
            return false;
        }
    }
}
