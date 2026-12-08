using System;
using System.Globalization;
using System.Threading;
using TrafficSim.Simulation;
using TrafficSim.Tests;

namespace TrafficSim.UI
{
    /// <summary>Console цэс</summary>
    public class ConsoleUI
    {
        private readonly SimConfig config;
        private readonly Simulator sim;
        private bool eof;   // оролт дууссан (Ctrl+Z / Ctrl+D)

        public ConsoleUI(SimConfig config)
        {
            this.config = config;
            sim = new Simulator(config);
        }

        public void Run()
        {
            while (!eof)
            {
                Console.WriteLine();
                Console.WriteLine("========== Уулзварын симуляц — B хувилбар ==========");
                Console.WriteLine("Алхам: " + sim.Step + " | Seed: " + config.Seed +
                                  " | Оргил ачаалал: " + (config.Peak.Enabled ? "Асаалттай" : "Унтраалттай") +
                                  " | Ухаалаг гэрэл: " + (config.SmartLight ? "Асаалттай" : "Унтраалттай") +
                                  " | Идэвхтэй осол: " + sim.Accidents.ActiveCount);
                Console.WriteLine(" 1. Тохиргоо (seed, магадлал, гэрлийн хугацаа)");
                Console.WriteLine(" 2. Симуляц ажиллуулах — N алхам (хурдан)");
                Console.WriteLine(" 3. Анимацтай ажиллуулах (дурын товч дарж зогсооно)");
                Console.WriteLine(" 4. Гараар машин нэмэх");
                Console.WriteLine(" 5. Осол үүсгэх (чиглэл хаах)");
                Console.WriteLine(" 6. Сүүлийн ослыг арилгах");
                Console.WriteLine(" 7. Оргил ачааллын горим");
                Console.WriteLine(" 8. Төлөв ба статистик");
                Console.WriteLine(" 9. Машин ID-аар хайх");
                Console.WriteLine("10. Замын граф ба маршрут");
                Console.WriteLine("11. Дахин эхлүүлэх (reset)");
                Console.WriteLine("12. Тест ажиллуулах");
                Console.WriteLine("13. Ухаалаг гэрлэн дохио");
                Console.WriteLine(" 0. Гарах");

                int choice = ReadInt("Сонголт", 0, 13, -1);
                if (eof)
                    return;
                Console.WriteLine();

                switch (choice)
                {
                    case 1: SettingsMenu(); break;
                    case 2: RunFast(); break;
                    case 3: RunAnimated(); break;
                    case 4: AddCarManually(); break;
                    case 5: CreateAccident(); break;
                    case 6: ClearAccident(); break;
                    case 7: PeakMenu(); break;
                    case 8:
                        Renderer.PrintState(sim);
                        Renderer.PrintStatistics(sim);
                        break;
                    case 9: FindCar(); break;
                    case 10: Renderer.PrintGraph(sim); break;
                    case 11:
                        sim.Reset();
                        Console.WriteLine("Симуляц дахин эхэллээ (алхам 0, seed " + config.Seed + ").");
                        break;
                    case 12: TestRunner.RunAll(); break;
                    case 13: SmartMenu(); break;
                    case 0: return;
                    default: Console.WriteLine("Буруу сонголт."); break;
                }
            }
        }

        // ---------------- Ажиллуулах ----------------

        private void RunFast()
        {
            int n = ReadInt("Хэдэн алхам", 1, 1000000, 100);
            sim.Run(n);
            Renderer.PrintState(sim);
        }

        private void RunAnimated()
        {
            int max = ReadInt("Хамгийн ихдээ хэдэн алхам (0 = хязгааргүй)", 0, 1000000, 0);
            int delay = ReadInt("Алхам хоорондын саатал, мс", 0, 5000, 300);
            Console.WriteLine("Эхэллээ. Дурын товч дарж зогсооно.");
            Thread.Sleep(500);

            int done = 0;
            while (max == 0 || done < max)
            {
                sim.StepOnce();
                done++;
                TryClear();
                Renderer.PrintState(sim);
                Console.WriteLine("(дурын товч — зогсоох)");
                Thread.Sleep(delay);
                if (KeyPressed())
                    break;
            }
            Console.WriteLine("Зогслоо. Алхам " + sim.Step + ". Цэсний 2 эсвэл 3-аар үргэлжлүүлнэ.");
        }

        private static void TryClear()
        {
            try { Console.Clear(); } catch (Exception) { /* оролт/гаралт чиглүүлэгдсэн үед */ }
        }

        private static bool KeyPressed()
        {
            try
            {
                if (Console.KeyAvailable)
                {
                    Console.ReadKey(true);
                    return true;
                }
            }
            catch (InvalidOperationException) { }
            return false;
        }

        // ---------------- Машин ----------------

        private void AddCarManually()
        {
            int d = ReadDirection();
            if (d < 0) return;
            Console.WriteLine("Эргэлт: 0-Шулуун, 1-Зүүн эргэх, 2-Баруун эргэх");
            int turn = ReadInt("Эргэлт", 0, 2, 0);
            int count = ReadInt("Хэдэн машин", 1, 1000, 1);
            for (int i = 0; i < count; i++)
            {
                Car c = sim.AddCar(d, (Turn)turn, true);
                string where = c.QueueDirection < 0
                    ? "хажуу гудамжаар шууд гарсан"
                    : Dir.Names[c.QueueDirection] + " дараалалд орлоо";
                Console.WriteLine("  Нэмэгдлээ: " + c + " → " + where);
            }
        }

        private void FindCar()
        {
            int id = ReadInt("Машины ID", 1, int.MaxValue, 1);
            int dir, pos;
            Car car;
            if (sim.FindCar(id, out dir, out pos, out car))
                Console.WriteLine("Олдлоо: " + car + " — " + Dir.Names[dir] + " дараалалд " + (pos + 1) + "-р байранд.");
            else
                Console.WriteLine("#" + id + " машин дараалалд алга (нэвтэрсэн эсвэл хараахан ирээгүй).");
        }

        // ---------------- Осол (№7) ----------------

        private void CreateAccident()
        {
            int d = ReadDirection();
            if (d < 0) return;
            int duration = ReadInt("Үргэлжлэх алхам (0 = гараар арилгах хүртэл)", 0, 100000, 30);
            string msg;
            if (sim.CreateAccident(d, duration, out msg))
            {
                Console.WriteLine("Үүслээ: " + msg);
                Console.WriteLine("Дахин зохицуулалт:");
                Console.WriteLine("  - " + Dir.Names[d] + " чиглэлд ногоон гэрэл өгөхгүй, хугацааг нь бусдад хуваарилна.");
                Console.WriteLine("  - Тэнд шинээр ирэх машин хөрш чиглэлийн дараалалд шилжинэ.");
                Console.WriteLine("  - " + Dir.Names[d] + " руу гарах машин тойруу замаар явна: " +
                                  sim.Net.PathToString(sim.Net.RouteFromCenter(d)));
                Console.WriteLine("  - Аль хэдийн хүлээж байсан " + sim.Queues[d].Count + " машин осол арилтал хүлээнэ.");
            }
            else
            {
                Console.WriteLine("Үүсгэж чадсангүй: " + msg);
            }
        }

        private void ClearAccident()
        {
            Accident a = sim.ClearLastAccident();
            if (a == null)
                Console.WriteLine("Идэвхтэй осол алга.");
            else
                Console.WriteLine("Арилгалаа: " + a + ". " + Dir.Names[a.Direction] + " чиглэл дахин нээгдлээ.");
        }

        // ---------------- Тохиргоо ----------------

        private void SettingsMenu()
        {
            while (!eof)
            {
                Console.WriteLine("--- Тохиргоо ---");
                Console.WriteLine("Seed: " + config.Seed);
                for (int d = 0; d < Dir.Count; d++)
                    Console.WriteLine("  " + Dir.Names[d].PadRight(7) + " магадлал " + Renderer.F(config.Probability[d]) +
                                      ", ногоон " + config.GreenTime[d]);
                Console.WriteLine("Шар: " + config.YellowTime + ", нэг алхамд нэвтрэх: " + config.FlowPerStep);
                Console.WriteLine(" 1. Seed   2. Магадлал   3. Ногоон хугацаа   4. Шар хугацаа   5. Нэвтрэх тоо   0. Буцах");
                int c = ReadInt("Сонголт", 0, 5, 0);
                if (c == 0)
                    return;

                switch (c)
                {
                    case 1:
                        config.Seed = ReadInt("Seed", int.MinValue, int.MaxValue, config.Seed);
                        break;
                    case 2:
                        if (ReadYes("Бүх чиглэлд ижил утга оноох уу"))
                        {
                            double p = ReadDouble("Магадлал (0-1)", 0, 1, 0.3);
                            for (int d = 0; d < Dir.Count; d++)
                                config.Probability[d] = p;
                        }
                        else
                        {
                            for (int d = 0; d < Dir.Count; d++)
                                config.Probability[d] = ReadDouble(Dir.Names[d] + " (0-1)", 0, 1, config.Probability[d]);
                        }
                        break;
                    case 3:
                        for (int d = 0; d < Dir.Count; d++)
                            config.GreenTime[d] = ReadInt(Dir.Names[d] + " ногоон", 1, 1000, config.GreenTime[d]);
                        break;
                    case 4:
                        config.YellowTime = ReadInt("Шар", 1, 100, config.YellowTime);
                        break;
                    case 5:
                        config.FlowPerStep = ReadInt("Нэг алхамд нэвтрэх машин", 1, 10, config.FlowPerStep);
                        break;
                }
                sim.Reset();
                Console.WriteLine("Тохиргоо өөрчлөгдсөн тул симуляц шинээр эхэллээ.");
            }
        }

        private void PeakMenu()
        {
            PeakProfile peak = config.Peak;
            Console.WriteLine("--- Оргил ачаалал (№6) ---");
            Console.WriteLine("Төлөв: " + (peak.Enabled ? "Асаалттай" : "Унтраалттай") + ", үеийн урт: " + peak.PeriodLength + " алхам");
            for (int p = 0; p < PeakProfile.PeriodCount; p++)
            {
                string line = "  " + PeakProfile.PeriodNames[p].PadRight(6) + ": ";
                for (int d = 0; d < Dir.Count; d++)
                    line += Dir.Names[d] + "=" + Renderer.F(peak.Prob[p, d]) + "  ";
                Console.WriteLine(line);
            }
            Console.WriteLine(" 1. Асаах/унтраах   2. Үеийн урт   3. Магадлал засах   0. Буцах");
            int c = ReadInt("Сонголт", 0, 3, 0);
            if (c == 0)
                return;

            if (c == 1)
            {
                peak.Enabled = !peak.Enabled;
            }
            else if (c == 2)
            {
                peak.PeriodLength = ReadInt("Үеийн урт (алхам)", 1, 100000, peak.PeriodLength);
            }
            else
            {
                Console.WriteLine("Үе: 0-Өглөө, 1-Өдөр, 2-Орой");
                int p = ReadInt("Үе", 0, 2, 0);
                for (int d = 0; d < Dir.Count; d++)
                    peak.Prob[p, d] = ReadDouble(Dir.Names[d] + " (0-1)", 0, 1, peak.Prob[p, d]);
            }
            sim.Reset();
            Console.WriteLine("Оргил ачаалал: " + (peak.Enabled ? "Асаалттай" : "Унтраалттай") + ". Симуляц шинээр эхэллээ.");
        }

        private void SmartMenu()
        {
            Console.WriteLine("--- Ухаалаг гэрлэн дохио (№1) ---");
            Console.WriteLine("Төлөв: " + (config.SmartLight ? "Асаалттай" : "Унтраалттай") +
                              ", ногоон хугацаа " + config.SmartMinGreen + "-" + config.SmartMaxGreen + " алхам");
            Console.WriteLine("Асаалттай үед ногоон хугацаа = дарааллын урт / нэг алхамд нэвтрэх тоо (мужид хязгаарлана),");
            Console.WriteLine("машингүй чиглэлийг алгасна.");
            Console.WriteLine(" 1. Асаах/унтраах   2. Хамгийн бага/их хугацаа   3. Тогтмол ба ухаалгийг харьцуулах   0. Буцах");
            int c = ReadInt("Сонголт", 0, 3, 0);
            if (c == 0)
                return;
            if (c == 1)
            {
                config.SmartLight = !config.SmartLight;
            }
            else if (c == 2)
            {
                config.SmartMinGreen = ReadInt("Хамгийн бага ногоон", 1, 1000, config.SmartMinGreen);
                config.SmartMaxGreen = ReadInt("Хамгийн их ногоон", config.SmartMinGreen, 1000, Math.Max(config.SmartMaxGreen, config.SmartMinGreen));
            }
            else
            {
                CompareSmart();
                return;
            }
            sim.Reset();
            Console.WriteLine("Ухаалаг гэрэл: " + (config.SmartLight ? "Асаалттай" : "Унтраалттай") + ". Симуляц шинээр эхэллээ.");
        }

        /// <summary>Одоогийн тохиргоогоор тогтмол ба ухаалаг гэрлийг ижил seed-ээр ажиллуулж харьцуулна.</summary>
        private void CompareSmart()
        {
            int steps = ReadInt("Хэдэн алхмаар харьцуулах", 1, 1000000, 1000);
            bool old = config.SmartLight;

            config.SmartLight = false;
            Simulator fixedSim = new Simulator(config);
            fixedSim.Run(steps);

            config.SmartLight = true;
            Simulator smartSim = new Simulator(config);
            smartSim.Run(steps);

            config.SmartLight = old;

            Console.WriteLine("Seed " + config.Seed + ", " + steps + " алхам:");
            Console.WriteLine("Горим       Нэвтэрсэн  Хүлээж буй  Дунд.хүлээлт");
            Console.WriteLine("Тогтмол   " + fixedSim.Stats.TotalPassed().ToString().PadLeft(11) +
                              fixedSim.TotalWaiting().ToString().PadLeft(12) + Renderer.F(fixedSim.Stats.OverallAvgWait()).PadLeft(14));
            Console.WriteLine("Ухаалаг   " + smartSim.Stats.TotalPassed().ToString().PadLeft(11) +
                              smartSim.TotalWaiting().ToString().PadLeft(12) + Renderer.F(smartSim.Stats.OverallAvgWait()).PadLeft(14));
        }

        // ---------------- Оролт ----------------

        private string ReadLine(string prompt)
        {
            Console.Write(prompt + ": ");
            string s = Console.ReadLine();
            if (s == null)
            {
                eof = true;
                return null;
            }
            return s.Trim();
        }

        private int ReadDirection()
        {
            Console.WriteLine("Чиглэл: 0-Хойд, 1-Зүүн, 2-Өмнөд, 3-Баруун");
            return ReadInt("Чиглэл", 0, 3, -1);
        }

        /// <summary>Хоосон Enter → def. Мужаас гадуур бол дахин асууна.</summary>
        private int ReadInt(string prompt, int min, int max, int def)
        {
            while (true)
            {
                string s = ReadLine(prompt + (def >= min && def <= max ? " [" + def + "]" : ""));
                if (s == null || s.Length == 0)
                    return def;
                int v;
                if (int.TryParse(s, out v) && v >= min && v <= max)
                    return v;
                Console.WriteLine("  " + min + "-" + max + " хооронд бүхэл тоо оруулна уу.");
            }
        }

        private double ReadDouble(string prompt, double min, double max, double def)
        {
            while (true)
            {
                string s = ReadLine(prompt + " [" + Renderer.F(def) + "]");
                if (s == null || s.Length == 0)
                    return def;
                double v;
                if (double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v)
                    && v >= min && v <= max)
                    return v;
                Console.WriteLine("  " + min + "-" + max + " хооронд тоо оруулна уу (жишээ 0.3).");
            }
        }

        private bool ReadYes(string prompt)
        {
            string s = ReadLine(prompt + " (т/ү)");
            return s != null && (s == "т" || s == "Т" || s == "y" || s == "Y");
        }
    }
}
