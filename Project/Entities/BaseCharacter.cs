using Project.Items;
using Project.Utils;

namespace Project.Entities
{
    public class BaseCharacter : BaseEntity
    {
        protected int _level;
        public ChangingValue HP;

        public BaseCharacter(string name, int level) : base(name)
        {
            this._level = level;
        }
        public int GetLevel() => _level;
    }
}
