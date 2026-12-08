using TrafficSim.DataStructures;

namespace TrafficSim.Simulation
{
    /// <summary>Нэг осол</summary>
    public class Accident
    {
        public readonly int Id;
        public readonly int Direction;
        public readonly int StartStep;   // осол гарсан үеийн алхам (дараагийн алхмаас нөлөөлнө)
        public readonly int Duration;    // үргэлжлэх алхам, 0 = гараар арилгах хүртэл

        public Accident(int id, int direction, int startStep, int duration)
        {
            Id = id;
            Direction = direction;
            StartStep = startStep;
            Duration = duration;
        }

        /// <summary>StartStep+1 ... StartStep+Duration алхамд идэвхтэй.</summary>
        public bool IsExpiredAt(int step)
        {
            return Duration > 0 && step > StartStep + Duration;
        }

        /// <summary>step алхам дууссаны дараа үлдсэн алхам. Хугацаагүй бол -1.</summary>
        public int RemainingAfter(int step)
        {
            if (Duration == 0)
                return -1;
            int r = StartStep + Duration - step;
            return r < 0 ? 0 : r;
        }

        public override string ToString()
        {
            string s = "Осол #" + Id + ": " + Dir.Names[Direction] + " чиглэл, " + StartStep + "-р алхмаас";
            s += Duration == 0 ? ", гараар арилгах хүртэл" : ", " + Duration + " алхам";
            return s;
        }
    }

    /// <summary>
    /// №7 Ослын нөхцөл. Идэвхтэй ослуудыг өөрийн ArrayStack-д хадгална.
    ///   - Create: замыг граф дээр хааж, гэрлэн дохиог мэдэгдэнэ, стекд Push
    ///   - ClearLast: хамгийн сүүлд гарсан ослыг Pop хийж замыг нээнэ (LIFO)
    ///   - ClearExpired: хугацаа дууссан ослуудыг стекийн дундаас ч устгана —
    ///     бүгдийг түр стек рүү Pop/Push хийгээд, үлдэхийг нь буцааж Push (дараалал хадгалагдана)
    /// </summary>
    public class AccidentManager
    {
        public const int MaxActive = 3;   // дор хаяж 1 чиглэл нээлттэй үлдэнэ

        private readonly ArrayStack<Accident> active = new ArrayStack<Accident>(4);
        private readonly RoadNetwork net;
        private readonly TrafficLight light;
        private int nextId = 1;

        public int TotalCreated { get; private set; }
        public int TotalCleared { get; private set; }

        public AccidentManager(RoadNetwork net, TrafficLight light)
        {
            this.net = net;
            this.light = light;
        }

        public int ActiveCount { get { return active.Count; } }

        public bool Create(int dir, int currentStep, int duration, out string message)
        {
            if (!Dir.IsValid(dir))
            {
                message = "Буруу чиглэл.";
                return false;
            }
            if (duration < 0)
            {
                message = "Хугацаа сөрөг байж болохгүй.";
                return false;
            }
            if (net.IsClosed(dir))
            {
                message = Dir.Names[dir] + " чиглэл аль хэдийн хаалттай байна.";
                return false;
            }
            if (active.Count >= MaxActive)
            {
                message = "Нэгэн зэрэг " + MaxActive + "-аас олон чиглэл хаах боломжгүй.";
                return false;
            }

            Accident a = new Accident(nextId++, dir, currentStep, duration);
            net.Close(dir);
            active.Push(a);
            light.OnDirectionClosed(dir);
            TotalCreated++;
            message = a.ToString();
            return true;
        }

        /// <summary>Хамгийн сүүлийн ослыг арилгана. Осол байхгүй бол null. O(1)</summary>
        public Accident ClearLast()
        {
            Accident a;
            if (!active.TryPop(out a))
                return null;
            net.Open(a.Direction);
            TotalCleared++;
            return a;
        }

        /// <summary>Хугацаа нь дууссан ослуудыг арилгана. O(k), k = идэвхтэй ослын тоо</summary>
        public int ClearExpired(int step)
        {
            if (active.IsEmpty)
                return 0;

            ArrayStack<Accident> temp = new ArrayStack<Accident>(active.Count);
            int cleared = 0;
            while (!active.IsEmpty)
            {
                Accident a = active.Pop();
                if (a.IsExpiredAt(step))
                {
                    net.Open(a.Direction);
                    cleared++;
                }
                else
                {
                    temp.Push(a);
                }
            }
            while (!temp.IsEmpty)
                active.Push(temp.Pop());   // анхны дарааллаар буцаана

            TotalCleared += cleared;
            return cleared;
        }

        /// <summary>Тухайн чиглэлийн идэвхтэй ослыг хайна. O(k)</summary>
        public Accident FindByDirection(int dir)
        {
            Accident a;
            return active.TryFind(x => x.Direction == dir, out a) ? a : null;
        }

        /// <summary>Идэвхтэй ослууд (хамгийн сүүлийнх нь эхэндээ)</summary>
        public Accident[] ActiveAccidents()
        {
            return active.ToArray();
        }
    }
}
