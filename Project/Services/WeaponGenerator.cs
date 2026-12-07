using Project.Items;
using Project.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Services
{
    public class WeaponGenerator : ItemGenerator<Weapon>
    {
        public WeaponGenerator()
        {
            this.names = new string[] { "Меч", "Палиця", "Бастард", "Шабля", "Рондель" };
        }

        public override Weapon CreateOne()
        {
            int damage = CustomRandom.GetRandomNumber(1, 100);

            return new Weapon(this.ChooseRandomName(), damage * 50, damage);
        }

        public override List<Weapon> CreateMany(int amount)
        {
            List<Weapon> list = new List<Weapon>(amount);

            for (int i = 0; i < amount; i++)
            {
                list.Add(CreateOne());
            }

            return list;
        }
    }
}
