using TrafficSim.DataStructures;

namespace TrafficSim.Simulation
{
    /// <summary>Симуляцын статистик (энгийн массивууд)</summary>
    public class Statistics
    {
        public readonly int[] Arrived = new int[Dir.Count];       // анх ирсэн чиглэлээр
        public readonly int[] Passed = new int[Dir.Count];        // нэвтэрсэн дарааллын чиглэлээр
        public readonly long[] TotalWait = new long[Dir.Count];   // нэвтэрсэн машинуудын нийт хүлээлт
        public readonly int[] MaxQueue = new int[Dir.Count];
        public readonly long[] QueueSum = new long[Dir.Count];    // дундаж дарааллын уртыг тооцоход
        public readonly int[] Rerouted = new int[Dir.Count];      // осолын улмаас өөр чиглэл рүү шилжсэн (анх ирсэн чиглэлээр)
        public readonly int[] Detoured = new int[Dir.Count];      // гарах зам хаалттай тул тойруугаар гарсан (гарах чиглэлээр)
        public readonly int[] ClosedSteps = new int[Dir.Count];   // хэдэн алхам хаалттай байсан

        public readonly int[] PeriodArrived = new int[PeakProfile.PeriodCount];
        public readonly int[] PeriodPassed = new int[PeakProfile.PeriodCount];
        public readonly long[] PeriodWait = new long[PeakProfile.PeriodCount];

        public int SideExit;      // хажуугийн гудамжаар шууд зорьсон газраа хүрсэн (уулзвар дайраагүй)
        public int ManualAdded;
        public int MaxWait;
        public int Steps;

        public void RecordArrival(Car car)
        {
            Arrived[car.Origin]++;
            PeriodArrived[car.Period]++;
            if (car.Manual)
                ManualAdded++;
        }

        public void RecordPass(Car car, int step)
        {
            int wait = step - car.ArrivalStep;
            if (wait < 0)
                wait = 0;
            Passed[car.QueueDirection]++;
            TotalWait[car.QueueDirection] += wait;
            PeriodPassed[car.Period]++;
            PeriodWait[car.Period] += wait;
            if (wait > MaxWait)
                MaxWait = wait;
        }

        /// <summary>Алхмын төгсгөлд дуудагдана (4-р үйлдэл)</summary>
        public void Update(int step, LinkedQueue<Car>[] queues, RoadNetwork net)
        {
            Steps = step;
            for (int d = 0; d < Dir.Count; d++)
            {
                int len = queues[d].Count;
                if (len > MaxQueue[d])
                    MaxQueue[d] = len;
                QueueSum[d] += len;
                if (net.IsClosed(d))
                    ClosedSteps[d]++;
            }
        }

        public double AvgWait(int d)
        {
            return Passed[d] == 0 ? 0.0 : (double)TotalWait[d] / Passed[d];
        }

        public double AvgQueue(int d)
        {
            return Steps == 0 ? 0.0 : (double)QueueSum[d] / Steps;
        }

        public double PeriodAvgWait(int p)
        {
            return PeriodPassed[p] == 0 ? 0.0 : (double)PeriodWait[p] / PeriodPassed[p];
        }

        public int TotalArrived()
        {
            int s = 0;
            for (int d = 0; d < Dir.Count; d++)
                s += Arrived[d];
            return s;
        }

        public int TotalPassed()
        {
            int s = 0;
            for (int d = 0; d < Dir.Count; d++)
                s += Passed[d];
            return s;
        }

        public double OverallAvgWait()
        {
            long w = 0;
            int p = 0;
            for (int d = 0; d < Dir.Count; d++)
            {
                w += TotalWait[d];
                p += Passed[d];
            }
            return p == 0 ? 0.0 : (double)w / p;
        }

        /// <summary>Хамгийн олон машин ирсэн чиглэл</summary>
        public int BusiestDirection()
        {
            int best = 0;
            for (int d = 1; d < Dir.Count; d++)
            {
                if (Arrived[d] > Arrived[best])
                    best = d;
            }
            return best;
        }
    }
}
