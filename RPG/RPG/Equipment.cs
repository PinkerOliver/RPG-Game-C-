using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    //classok = agyhugykő szimulator meg akarom olni magam
    
        public class Equipment
        {
            public string Name { get; set; }
            public string Slot { get; set; } // Weapon, Armor, Helmet
            public int ExtraDamage { get; set; }
            public int MagicPower { get; set; }
            public int Defense { get; set; }
            public int DefenseShread { get; set; }
            public int LifeSteal { get; set; }
            public int ManaSteal { get; set; }
            public int HealthBonus { get; set; }
            public int ManaBonus { get; set; }
            public int ManaCost { get; set; }
            public int HealthCost { get; set; }
            public int StaminaCost { get; set; }
            public int Price { get; set; }

            public Equipment(
                string name,
                string slot,
                int attackBonus,
                int defenseBonus,                
                int magicPower,
                int defenseshread,
                int lifeSteal,
                int manaSteal,
                int healthBonus,
                int manaBonus,
                int manaCost,
                int healthCost,
                int staminaCost,
                int price)
            {
                Name = name;
                Slot = slot;
                ExtraDamage = attackBonus;
                Defense = defenseBonus;
                MagicPower = magicPower;
                DefenseShread = defenseshread;
                LifeSteal = lifeSteal;
                ManaSteal = manaSteal;
                HealthBonus = healthBonus;
                ManaBonus = manaBonus;  
                ManaCost = manaCost;
                HealthCost = healthCost;
                StaminaCost = staminaCost;
                Price = price;
            }
        }
    
}
