using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Project.Entities
{
    public class Player
    {
        public string name = "Пабло Эскобар";
        public int LevelCup = 100;
        public int Experience = 0;
        public int Strength = 0;
        public int Endurance = 0;
        public int Intelligence = 0;

        public Player()
        {
        }

        public Player(string name, int levelCup, int experience, int strength, int endurance, int intelligence)
        {
            this.name = name;
            this.LevelCup = levelCup;
            this.Experience = experience;
            this.Strength = strength;
            this.Endurance = endurance;
            this.Intelligence = intelligence;
        }
    }
}
