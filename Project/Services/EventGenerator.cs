using Project.Entities;
using Project.Items;
using Project.Utils;
using System;

namespace Project.Services
{
    public class StreetEvent
    {
        public string Title;
        public string Description;
        public string RiskText;
        public string LeaveText;
        public Func<Player, string> OnRisk;
        public Func<Player, string> OnLeave;
    }

    public static class EventGenerator
    {
        private static readonly WeaponGenerator _weaponGen = new WeaponGenerator();

        public static StreetEvent CreateRandom()
        {
            int pick = CustomRandom.GetRandomNumber(1, 5);

            if (pick == 1)
            {
                return new StreetEvent
                {
                    Title = "Відкритий бус біля гаражів",
                    Description = "Водія немає, усередині кілька коробок і спортивна сумка.",
                    RiskText = "Ризикнути",
                    LeaveText = "Піти",
                    OnRisk = p =>
                    {
                        if (CustomRandom.GetRandomNumber(1, 100) <= 60)
                        {
                            int cash = 110 + 35 * p.GetLevel();
                            p.AddGold(cash);
                            p.AddExperience(30);
                            return $"У сумці була каса: +${cash} і +30 авторитету.";
                        }
                        int dmg = SafeDamage(p, 160 + 25 * p.GetLevel());
                        return $"Усередині чекала розтяжка: -{dmg} HP.";
                    },
                    OnLeave = p => "Тихо відійшов. Без здобичі, але цілий."
                };
            }

            if (pick == 2)
            {
                return new StreetEvent
                {
                    Title = "Блокпост на виїзді",
                    Description = "Копи гальмують машини вибірково, попереду є вузький провулок.",
                    RiskText = "Ризикнути",
                    LeaveText = "Піти",
                    OnRisk = p =>
                    {
                        if (CustomRandom.GetRandomNumber(1, 100) <= 55)
                        {
                            p.AddExperience(55);
                            return "Проскочив нахабно й чисто: +55 авторитету.";
                        }
                        int fine = Math.Min(p.GetGold(), 40 + 15 * p.GetLevel());
                        if (fine > 0) p.TrySpendGold(fine);
                        return fine > 0
                            ? $"Довелося відкупитися на місці: -${fine}."
                            : "Обійшлося без грошей, але нерви спалив.";
                    },
                    OnLeave = p =>
                    {
                        p.AddExperience(10);
                        return "Об'їхав дворами без шуму: +10 авторитету.";
                    }
                };
            }

            if (pick == 3)
            {
                return new StreetEvent
                {
                    Title = "Злив від інформатора",
                    Description = "Знайомий стукач шепоче про схованку за старим складом.",
                    RiskText = "Ризикнути",
                    LeaveText = "Піти",
                    OnRisk = p =>
                    {
                        if (CustomRandom.GetRandomNumber(1, 100) <= 50)
                        {
                            Weapon gun = _weaponGen.CreateOne();
                            p.AddWeapon(gun);
                            return $"Схованка справжня. Взяв {gun.GetName()} (+{gun.GetDamage()} шкоди).";
                        }
                        int dmg = SafeDamage(p, 140 + 20 * p.GetLevel());
                        return $"Інформатор здав тебе конкурентам: -{dmg} HP.";
                    },
                    OnLeave = p => "Не повівся. Інформатор ще пошкодує."
                };
            }

            if (pick == 4)
            {
                return new StreetEvent
                {
                    Title = "Підпільний стіл",
                    Description = "У підвалі грають по-крупному. Є вільне місце на одну роздачу.",
                    RiskText = "Ризикнути",
                    LeaveText = "Піти",
                    OnRisk = p =>
                    {
                        if (CustomRandom.GetRandomNumber(1, 100) <= 50)
                        {
                            int win = 140 + 40 * p.GetLevel();
                            p.AddGold(win);
                            return $"Зірвав банк: +${win}.";
                        }
                        int loss = Math.Min(p.GetGold(), 70 + 20 * p.GetLevel());
                        if (loss > 0) p.TrySpendGold(loss);
                        return loss > 0
                            ? $"Карта не пішла: -${loss}."
                            : "Грати було ні на що — виставили за двері.";
                    },
                    OnLeave = p => "Не ліз у чужу гру. Гроші при тобі."
                };
            }

            return new StreetEvent
            {
                Title = "Аптечка з розбитої швидкої",
                Description = "Біля мосту димить машина, поруч валяється сумка з медикаментами.",
                RiskText = "Ризикнути",
                LeaveText = "Піти",
                OnRisk = p =>
                {
                    if (CustomRandom.GetRandomNumber(1, 100) <= 70)
                    {
                        p.HP.Increase(250);
                        return "Перев'язався на місці: +250 HP.";
                    }
                    int fine = Math.Min(p.GetGold(), 35);
                    if (fine > 0) p.TrySpendGold(fine);
                    return fine > 0
                        ? $"Під'їхав патруль, ледве злиняв і загубив ${fine}."
                        : "Під'їхав патруль — ледве втік без втрат.";
                },
                OnLeave = p => "Не став світитися біля сирен."
            };
        }

        private static int SafeDamage(Player p, int amount)
        {
            int maxAllowed = Math.Max(0, p.HP.GetCurrent() - 1);
            int actual = Math.Min(amount, maxAllowed);
            if (actual > 0) p.HP.Decrease(actual);
            return actual;
        }
    }
}