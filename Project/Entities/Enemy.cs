using Project.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Entities
{

    public class Enemy : BaseCharacter
    {
        protected int _attack = 0;
        protected int _defense = 0;
        protected int _rewardGold = 0;
        protected int _rewardXp = 0;

        public Enemy(string name, int level) : base(name, level)
        {
            _attack = 25 * level;
            _defense = 10 * level;
            this.HP = new ChangingValue(level * 500);

            _rewardGold = 20 * level;
            _rewardXp = 50 * level;
        }

        public int GetAttack() => _attack;
        public int GetDefense() => _defense;
        public int GetRewardGold() => _rewardGold;
        public int GetRewardXp() => _rewardXp;

        public int Attack(Player target)
        {
            if (target == null || target.HP.GetCurrent() <= 0)
                return 0;

            return target.TakeDamage(this._attack);
        }
    }
}
