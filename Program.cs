using System;
using System.Globalization;
using System.Text;
using TrafficSim.Simulation;
using TrafficSim.Tests;
using TrafficSim.UI;

namespace TrafficSim
{
    public static class Program
    {
        /// <summary>
        /// Ажиллуулах хэлбэрүүд:
        ///   dotnet run                                   — интерактив цэс
        ///   dotnet run -- --test                         — бүх тест
        ///   dotnet run -- --seed 42 --steps 100 --p 0.3  — шууд ажиллуулж үр дүн хэвлэх
        ///   нэмэлт: --green 10 --yellow 3 --flow 2 --peak --period 100 --smart --accident 0:20:30
        ///   (--accident чиглэл:алхам:үргэлжлэх, чиглэл 0-Хойд 1-Зүүн 2-Өмнөд 3-Баруун)
        /// </summary>
        public static int Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = Encoding.UTF8;
                Console.InputEncoding = Encoding.UTF8;
            }
            catch (Exception)
            {
                // зарим орчинд кодчилол солих боломжгүй — үргэлжлүүлнэ
            }

            if (HasFlag(args, "--test"))
                return TestRunner.RunAll() == 0 ? 0 : 1;

            if (HasFlag(args, "--steps"))
                return RunHeadless(args);

            new ConsoleUI(new SimConfig()).Run();
            return 0;
        }

        private static int RunHeadless(string[] args)
        {
            SimConfig cfg = new SimConfig();
            cfg.Seed = GetInt(args, "--seed", cfg.Seed);
            int steps = GetInt(args, "--steps", 100);

            string p = GetValue(args, "--p");
            if (p != null)
            {
                double prob = double.Parse(p.Replace(',', '.'), CultureInfo.InvariantCulture);
                for (int d = 0; d < Dir.Count; d++)
                    cfg.Probability[d] = prob;
            }
            int green = GetInt(args, "--green", 0);
            if (green > 0)
                for (int d = 0; d < Dir.Count; d++)
                    cfg.GreenTime[d] = green;
            cfg.YellowTime = GetInt(args, "--yellow", cfg.YellowTime);
            cfg.FlowPerStep = GetInt(args, "--flow", cfg.FlowPerStep);
            cfg.Peak.Enabled = HasFlag(args, "--peak");
            cfg.SmartLight = HasFlag(args, "--smart");
            cfg.Peak.PeriodLength = GetInt(args, "--period", cfg.Peak.PeriodLength);

            Simulator sim = new Simulator(cfg);

            // Төлөвлөсөн осол: --accident чиглэл:алхам:үргэлжлэх
            int accDir = -1, accStep = 0, accDur = 0;
            string acc = GetValue(args, "--accident");
            if (acc != null)
            {
                string[] parts = acc.Split(':');
                if (parts.Length == 3)
                {
                    accDir = int.Parse(parts[0]);
                    accStep = int.Parse(parts[1]);
                    accDur = int.Parse(parts[2]);
                }
            }

            Console.WriteLine("Seed " + cfg.Seed + ", " + steps + " алхам" + (cfg.Peak.Enabled ? ", оргил ачаалал" : "") + (cfg.SmartLight ? ", ухаалаг гэрэл" : ""));
            for (int i = 0; i < steps; i++)
            {
                if (accDir >= 0 && sim.Step == accStep)
                {
                    string msg;
                    sim.CreateAccident(accDir, accDur, out msg);
                    Console.WriteLine(msg);
                }
                sim.StepOnce();
            }

            Renderer.PrintState(sim);
            Renderer.PrintStatistics(sim);
            return 0;
        }

        private static bool HasFlag(string[] args, string name)
        {
            for (int i = 0; i < args.Length; i++)
                if (args[i] == name)
                    return true;
            return false;
        }

        private static string GetValue(string[] args, string name)
        {
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name)
                    return args[i + 1];
            return null;
        }

        private static int GetInt(string[] args, string name, int def)
        {
            string v = GetValue(args, name);
            int r;
            return v != null && int.TryParse(v, out r) ? r : def;
        }
    }
}
