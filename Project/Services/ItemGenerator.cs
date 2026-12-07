using Project.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Services
{
    public abstract class ItemGenerator<T>
    {
        protected string[] names;

        protected string ChooseRandomName()
        {
            return names[CustomRandom.GetRandomNumber(0, names.Length - 1)];
        }

        public ItemGenerator()
        {
        }

        public abstract T CreateOne();

        public abstract List<T> CreateMany(int amount);
    }
}
