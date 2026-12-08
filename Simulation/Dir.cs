using System;

namespace TrafficSim.Simulation
{
    /// <summary>Машины эргэлт</summary>
    public enum Turn
    {
        Straight = 0,   // шулуун
        Left = 1,       // зүүн эргэх
        Right = 2       // баруун эргэх
    }

    /// <summary>
    /// Дөрвөн чиглэлийн тогтмолууд ба туслах функцууд.
    /// Чиглэлийн дугаар нь граф дээрх "зам" оройн дугаартай ижил (0..3).
    /// </summary>
    public static class Dir
    {
        public const int North = 0;
        public const int East = 1;
        public const int South = 2;
        public const int West = 3;
        public const int Count = 4;

        public static readonly string[] Names = { "Хойд", "Зүүн", "Өмнөд", "Баруун" };
        public static readonly string[] TurnNames = { "Шулуун", "Зүүн эргэх", "Баруун эргэх" };

        public static int Opposite(int d)
        {
            return (d + 2) % Count;
        }

        /// <summary>
        /// Машин хаашаа гарахыг тооцоолно (баруун гар талын хөдөлгөөн).
        /// Жишээ: Хойдоос (урагш явж буй) ирсэн машин
        ///   шулуун → Өмнөд, зүүн эргэвэл → Зүүн, баруун эргэвэл → Баруун.
        /// </summary>
        public static int Exit(int origin, Turn turn)
        {
            switch (turn)
            {
                case Turn.Left:
                    return (origin + 1) % Count;
                case Turn.Right:
                    return (origin + 3) % Count;
                default:
                    return Opposite(origin);
            }
        }

        public static bool IsValid(int d)
        {
            return d >= 0 && d < Count;
        }
    }
}
