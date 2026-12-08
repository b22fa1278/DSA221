namespace TrafficSim.Simulation
{
    /// <summary>
    /// №6 Оргил ачааллын симуляц.
    /// Симуляцын алхмуудыг Өглөө → Өдөр → Орой → Өглөө ... үеүдэд хуваана.
    /// Үе бүр чиглэл тус бүрийн ирэх магадлалтай.
    ///   Өглөө: Хойд, Баруун (хот руу орох) ачаалалтай
    ///   Өдөр : бүх чиглэл тайван
    ///   Орой : Зүүн, Өмнөд (хотоос гарах) ачаалалтай
    /// </summary>
    public class PeakProfile
    {
        public const int PeriodCount = 3;
        public static readonly string[] PeriodNames = { "Өглөө", "Өдөр", "Орой" };

        public bool Enabled = false;
        public int PeriodLength = 100;   // нэг үе хэдэн алхам

        // Prob[үе, чиглэл]
        public readonly double[,] Prob =
        {
            { 0.45, 0.20, 0.15, 0.40 },   // Өглөө
            { 0.20, 0.20, 0.20, 0.20 },   // Өдөр
            { 0.15, 0.40, 0.45, 0.20 }    // Орой
        };

        /// <summary>Алхам аль үед хамаарах. 1..L → 0, L+1..2L → 1, 2L+1..3L → 2, дараа нь давтана.</summary>
        public int PeriodOf(int step)
        {
            if (step < 1)
                return 0;
            return ((step - 1) / PeriodLength) % PeriodCount;
        }
    }

    /// <summary>Симуляцын тохиргоо</summary>
    public class SimConfig
    {
        public int Seed = 42;
        public readonly double[] Probability = { 0.3, 0.3, 0.3, 0.3 };   // чиглэл бүрийн ирэх магадлал
        public readonly int[] GreenTime = { 10, 10, 10, 10 };              // ногоон хугацаа (алхам)
        public int YellowTime = 3;                                         // шар хугацаа (алхам)
        public int FlowPerStep = 2;                                        // ногоон үед 1 алхамд нэвтрэх машин
        public bool SmartLight = false;                                    // №1 ухаалаг гэрлэн дохио
        public int SmartMinGreen = 5;
        public int SmartMaxGreen = 30;
        public readonly PeakProfile Peak = new PeakProfile();
    }
}
