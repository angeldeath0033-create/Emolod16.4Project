using Project.Items;
using Project.Utils;
using System.Collections.Generic;

namespace Project.Services
{
    public class ArmorGenerator : ItemGenerator<Armor>
    {
        public ArmorGenerator()
        {
            this.names = new string[] { "Шкірянка", "Кевлар", "Броник копа", "Важкий жилет" };
        }

        public override Armor CreateOne()
        {
            int defence = CustomRandom.GetRandomNumber(5, 35);
            return new Armor(this.ChooseRandomName(), defence * 12, defence);
        }

        public override List<Armor> CreateMany(int amount)
        {
            List<Armor> list = new List<Armor>(amount);
            for (int i = 0; i < amount; i++)
                list.Add(CreateOne());
            return list;
        }
    }
}
