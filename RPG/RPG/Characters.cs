using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
        
   //WOHOOO AGYRAKKKKK MEGTOBB CLASSS
        public class Character
        {
            public Equipment Weapon { get; set; }
            public Equipment Armor { get; set; }
            public string Name { get; set; }
            public int HP { get; set; }
            public int Mana { get; set; }
            public int AttackPower { get; set; }
            public int HealPower { get; set; }
            public int RestPower { get; set; }
            public int MaxHp { get; set; }
            public int MaxMana { get; set; }
            public int Stamina { get; set; }
            public int MaxStamina { get; set; }
            public int StaminaRestPower { get; set; }
            public int ExtraDamage { get; set; }
            public int Gold { get; set; }
            public int StartGold { get; set; }
            public int BaseDefense { get; set; }            
            public int BaseMagicPower { get; set; }
            public int Defense { get; set; }
            
           
         public int TotalAttack
        {
            get
            {
                //tul sok ido volt mire erre ra jottem faszom, vegyszi valaki usson meg es tanitsa meg hogy hogy kell hasznalni a get setet mert ebben gpt span segitett
                int bonus = 0;

                if (Weapon != null)
                    bonus += Weapon.ExtraDamage + Weapon.MagicPower + Armor.MagicPower + Armor.ExtraDamage;

                return AttackPower + bonus;
            }
        }

        public int TotalDefense
        {
            get
            {
                int bonus = 0;

                if (Armor != null)
                    bonus += Armor.Defense;

                return BaseDefense + Defense + bonus;
            }
        }

        public Character(
                string name,
                int hp,
                int mana,
                int attackPower,
                int healPower,
                int restPower,
                int maxHp,
                int maxMana,
                int stamina,
                int maxStamina,
                int staminarestpower,
                int extraDamage,
                int gold,
                int startGold,
                int baseDefense,
                
                int baseMagicPower,
                int defense
                
                )
            {
                Name = name;
                HP = hp;
                Mana = mana;
                AttackPower = attackPower;
                HealPower = healPower;
                RestPower = restPower;
                MaxHp = maxHp;
                MaxMana = maxMana;
                Stamina = stamina;
                MaxStamina = maxStamina;
                StaminaRestPower = staminarestpower;
                ExtraDamage = extraDamage;
                Gold = gold;
                StartGold = startGold;
                BaseDefense = baseDefense;
                
                BaseMagicPower = baseMagicPower;
                Defense = defense;
                
        }
        
    }
}
