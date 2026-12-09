using Project.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Project.Items;


namespace Project.Entities
{
    public class Player : BaseCharacter
    {
        protected int _levelCup = 1000;
        protected int _expirience = 0;
        protected int _strength = 0;
        protected int _endurance = 0;
        protected int _agility = 0;
        protected int _intelligence = 0;
        public ChangingValue MP;
        protected int _gold = 500;
        protected Weapon _weapon = null;
        protected Armor _armor = null;

        public Player(string name) : base(name, 1)
        {
            this._strength = 50;
            this._endurance = 10;
            this._agility = 16;
            this._intelligence = 16;

            this.HP = new ChangingValue(this._endurance * 200);
            this.MP = new ChangingValue(this._intelligence * 100);
        }

        public int Attack(Enemy target)
        {
            if (target == null || target.HP.GetCurrent() <= 0)
                return 0;

            int rawDamage = OnePunch();

            int finalDamage = Math.Max(1, rawDamage - target.GetDefense());

            target.HP.Decrease(finalDamage);

            if (target.HP.GetCurrent() <= 0)
            {
                this._gold += target.GetRewardGold();
                AddExperience(target.GetRewardXp());
            }

            return finalDamage; 
        }

        public int TakeDamage(int incomingDamage)
        {
            int armorDefence = (_armor != null) ? _armor.GetDefence() : 0;
            int finalDamage = Math.Max(1, incomingDamage - armorDefence);

            this.HP.Decrease(finalDamage);
            return finalDamage;
        }

        public void AddExperience(int xp)
        {
            this._expirience += xp;
            while (this._expirience >= this._levelCup)
            {
                this._expirience -= this._levelCup;
                this._level++;
                this._levelCup = (int)(this._levelCup * 1.5);

                this._strength += 5;
                this._endurance += 2;
                this.HP.ChangeMax(this._endurance * 200);
            }
        }

        public void AddWeapon(Weapon weapon) => this._weapon = weapon;
        public void AddArmor(Armor armor) => this._armor = armor;

        public int OnePunch()
        {
            int attack = this._strength;

            if (_weapon != null)
            {
                attack += _weapon.GetDamage();
            }

            if (CustomRandom.GetRandomNumber(1, 100) <= (this._agility / 2))
            {
                attack *= 2;
            }

            return attack;
        }

        public int GetGold() => _gold;
        public int GetExperience() => _expirience;
        public int GetLevelCap() => _levelCup;
        public Weapon GetWeapon() => _weapon;
        public Armor GetArmor() => _armor;

        public void AddGold(int amount)
        {
            this._gold += amount;
        }

        public bool TrySpendGold(int amount)
        {
            if (this._gold >= amount)
            {
                this._gold -= amount;
                return true;
            }
            return false;
        }

    }
}
