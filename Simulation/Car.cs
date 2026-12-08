namespace TrafficSim.Simulation
{
    /// <summary>Нэг автомашин</summary>
    public class Car
    {
        public readonly int Id;
        public readonly int Origin;        // анх ирсэн чиглэл
        public readonly Turn Turn;
        public readonly int Destination;   // гарах чиглэл
        public readonly int ArrivalStep;   // ирсэн алхам
        public readonly int Period;        // ирсэн үе (Өглөө/Өдөр/Орой)

        public bool Manual;                // гараар нэмсэн эсэх
        public bool Rerouted;              // осолын улмаас өөр чиглэлийн дараалалд шилжсэн эсэх
        public bool Detoured;              // гарах зам нь хаалттай байсан тул тойруугаар гарсан эсэх
        public int QueueDirection;         // аль чиглэлийн дараалалд хүлээсэн (-1 = уулзвар дайралгүй гарсан)

        public Car(int id, int origin, Turn turn, int arrivalStep, int period)
        {
            Id = id;
            Origin = origin;
            Turn = turn;
            Destination = Dir.Exit(origin, turn);
            ArrivalStep = arrivalStep;
            Period = period;
            QueueDirection = origin;
        }

        public override string ToString()
        {
            string s = "#" + Id + " " + Dir.Names[Origin] + " → " + Dir.Names[Destination]
                       + " (" + Dir.TurnNames[(int)Turn] + ", " + ArrivalStep + "-р алхамд ирсэн)";
            if (Rerouted)
                s += " [ослоос болж шилжсэн]";
            return s;
        }
    }
}
