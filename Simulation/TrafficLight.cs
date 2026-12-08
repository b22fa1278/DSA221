using System;

namespace TrafficSim.Simulation
{
    /// <summary>Гэрлэн дохионы ерөнхий төлөв</summary>
    public enum LightState
    {
        Green,    // Current чиглэл ногоон
        Yellow,   // Current чиглэл шар
        AllRed    // бүх чиглэл хаалттай үед — хэнд ч ногоон өгөхгүй
    }

    /// <summary>Нэг чиглэлд харагдах өнгө</summary>
    public enum LightColor
    {
        Red,
        Yellow,
        Green,
        Closed   // осолоор хаагдсан
    }

    /// <summary>
    /// Гэрлэн дохио. Нэг удаад нэг чиглэл ногоон авна (Хойд → Зүүн → Өмнөд → Баруун ...).
    /// Ногоон → шар → (дараагийн чиглэл ногоон, бусад нь улаан).
    ///
    /// Ослын үеийн дахин зохицуулалт (№7):
    ///   - Хаалттай чиглэлийг ээлжээс алгасна.
    ///   - Хаалттай чиглэлүүдийн ногоон хугацааг нээлттэй чиглэлүүдэд тэнцүү хуваана
    ///     (EffectiveGreen). Ингэснээр мөчлөгийн урт бараг хэвээр, нэвтрүүлэх чадвар алдагдахгүй.
    ///   - Ногоон байх үед тухайн чиглэлд осол гарвал шууд шар руу шилжинэ.
    /// </summary>
    public class TrafficLight
    {
        private readonly int[] greenTime = new int[Dir.Count];
        private int yellowTime;
        private readonly Func<int, bool> isClosed;   // чиглэл хаалттай эсэхийг граф-аас асууна
        private int lastGreen;                       // хамгийн сүүлд ногоон авсан чиглэл

        public LightState State { get; private set; }
        public int Current { get; private set; }     // ногоон/шар байгаа чиглэл, AllRed үед -1
        public int Remaining { get; private set; }   // энэ алхмын дараа үлдсэн алхам

        public TrafficLight(int[] green, int yellow, Func<int, bool> isClosed)
        {
            if (green == null || green.Length != Dir.Count)
                throw new ArgumentException("4 чиглэлийн ногоон хугацаа хэрэгтэй.");
            for (int d = 0; d < Dir.Count; d++)
                SetGreenTime(d, green[d]);
            SetYellowTime(yellow);
            this.isClosed = isClosed ?? (x => false);
            Reset();
        }

        public int YellowTime { get { return yellowTime; } }

        public int GetGreenTime(int d)
        {
            return greenTime[d];
        }

        public void SetGreenTime(int d, int t)
        {
            if (t < 1)
                throw new ArgumentOutOfRangeException(nameof(t), "Хугацаа 1-ээс бага байж болохгүй.");
            greenTime[d] = t;
        }

        public void SetYellowTime(int t)
        {
            if (t < 1)
                throw new ArgumentOutOfRangeException(nameof(t), "Хугацаа 1-ээс бага байж болохгүй.");
            yellowTime = t;
        }

        /// <summary>Анхны төлөв: Хойд (эсвэл эхний нээлттэй) чиглэл ногоон.</summary>
        public void Reset()
        {
            lastGreen = Dir.Count - 1;   // дараагийнх нь 0 = Хойд
            StartNextGreen();
        }

        /// <summary>Ногоон чиглэл, ногоон байхгүй бол -1</summary>
        public int GreenDirection
        {
            get { return State == LightState.Green ? Current : -1; }
        }

        /// <summary>
        /// Дахин зохицуулсан ногоон хугацаа: үндсэн хугацаа + хаалттай чиглэлүүдийн
        /// хугацааны нийлбэрийг нээлттэй чиглэлийн тоонд хуваасан нэмэгдэл.
        /// Жишээ: 4×10, нэг нь хаалттай → бусад нь 10 + 10/3 = 13.
        /// </summary>
        public int EffectiveGreen(int d)
        {
            int closedSum = 0;
            int openCount = 0;
            for (int i = 0; i < Dir.Count; i++)
            {
                if (isClosed(i))
                    closedSum += greenTime[i];
                else
                    openCount++;
            }
            int bonus = openCount == 0 ? 0 : closedSum / openCount;
            return greenTime[d] + bonus;
        }

        /// <summary>
        /// Нэг алхам (1 секунд). Үлдсэн хугацаа байвал 1-ээр хасна, дууссан бол
        /// дараагийн төлөвт шилжинэ. Шилжсэн алхам нь шинэ төлөвийн эхний алхам болно.
        /// Ингэснээр ногоон 10 бол яг 10 алхам, шар 3 бол яг 3 алхам үргэлжилнэ.
        /// </summary>
        public void Tick()
        {
            if (Remaining > 0)
            {
                Remaining--;
                return;
            }

            if (State == LightState.Green)
            {
                State = LightState.Yellow;
                Remaining = yellowTime;
            }
            else
            {
                StartNextGreen();   // шар эсвэл бүгд-улаан дууссан
            }
            Remaining--;
        }

        private void StartNextGreen()
        {
            int next = NextOpen(lastGreen);
            if (next < 0)
            {
                // бүх чиглэл хаалттай — дараагийн алхамд дахин шалгана
                State = LightState.AllRed;
                Current = -1;
                Remaining = 1;
                return;
            }
            State = LightState.Green;
            Current = next;
            lastGreen = next;
            Remaining = EffectiveGreen(next);
        }

        // from-ийн дараагийн нээлттэй чиглэл (тойрч ирээд өөрөө ч байж болно)
        private int NextOpen(int from)
        {
            for (int k = 1; k <= Dir.Count; k++)
            {
                int d = (from + k) % Dir.Count;
                if (!isClosed(d))
                    return d;
            }
            return -1;
        }

        /// <summary>Осол гарсны дараа дуудагдана: ногоон чиглэл хаагдвал шар руу шилжинэ.</summary>
        public void OnDirectionClosed(int d)
        {
            if (State == LightState.Green && Current == d)
            {
                State = LightState.Yellow;
                Remaining = yellowTime;
            }
        }

        public LightColor ColorOf(int d)
        {
            if (isClosed(d))
                return LightColor.Closed;
            if (d == Current)
            {
                if (State == LightState.Green)
                    return LightColor.Green;
                if (State == LightState.Yellow)
                    return LightColor.Yellow;
            }
            return LightColor.Red;
        }
    }
}
