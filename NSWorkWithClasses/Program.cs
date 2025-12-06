using System;

namespace NSWorkWithClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player(15, "SmertPaketika");
            player.ShowInfo();
        }
    }

    class Player
    {
        private int _level;
        private string _name;

        public Player(int level, string name)
        {
            _level = level;
            _name = name;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Игрок {_name}, его уровень: {_level}");
        }
    }
}
