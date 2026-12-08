using Project.Entities;
using Project.Utils;
using System;

namespace Project.Services
{
    public class EnemyGenerator
    {
        private static string[] _enemyNames = new string[]
        {
            "Патрульний коп",
            "Детектив відділу",
            "Бійець спецназу SWAT",
            "Вуличний барига",
            "Кілер конкурентів",
            "Агент УБН (DEA)"
        };

        public static Enemy GenerateEnemy(int playerLevel)
        {
            string name = _enemyNames[CustomRandom.GetRandomNumber(0, _enemyNames.Length - 1)];

            int chance = CustomRandom.GetRandomNumber(1, 100);
            int level = playerLevel;

            if (chance <= 10) // 10% шанс: Бос / Спецзагін (+2 рівні)
            {
                level = playerLevel + 2;
                name = "🚨 ОСОБЛИВО НЕБЕЗПЕЧНИЙ: " + name;
            }
            else if (chance <= 35) // 25% шанс: Досвідчений супротивник (+1 рівень)
            {
                level = playerLevel + 1;
                name = "⚠️ Загартований " + name;
            }
            else if (chance <= 50) // 15% шанс: Новачок (-1 рівень)
            {
                level = Math.Max(1, playerLevel - 1);
            }

            return new Enemy(name, level);
        }
    }
}