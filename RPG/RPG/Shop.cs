using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
   //Nem akarok errol beszelni, faszom 620millio stat , legyszi verj meg
    /*Name = name;
    Slot = slot;
    ExtraDamage = attackBonus;
    Defense = defenseBonus;
    MagicPower = magicPower;
    MagicResist = magicResist;
    DefenseShread = defenseshread;
    Price = price;
                public int LifeSteal { get; set; }
public int ManaSteal { get; set; }
public int HealthBonus { get; set; }
public int ManaBonus { get; set; }
public int ManaCost { get; set; }
public int HealthCost { get; set; }*/
    public class Shop
    {
        public List<Equipment> Stock = new List<Equipment>();

        public Shop()
        {
            Stock.Add(new Equipment("Wood Sword", "Weapon", 5, 0, 0, 0, 0, 0, 0, 0, 0, 0,20, 20));
            Stock.Add(new Equipment("Iron Sword", "Weapon",
                10/*Extradamage*/
                , 0/*Defense*/,
                0/*MagicPower*/,
                0/*DefenseShread*/,
                0/*LifeSteam*/,
                0/*ManaSteal*/,
                0/*HealthBonus*/,
                0/*ManaBonus*/,
                0/*ManaCost*/,
                0/*HealthCost*/,
                25/*StaminaCost*/,
                50/*Price*/));
            Stock.Add(new Equipment("crazy armor or sum idk", "Armor", 0/*Extradamage*/, 10/*Defense*/, 0/*MagicPower*/, 0/*DefenseShread*/, 0/*LifeSteam*/,
                0/*ManaSteal*/,
                0/*HealthBonus*/,
                0/*ManaBonus*/,
                0/*ManaCost*/,
                0/*HealthCost*/, 0/*StaminaCost*/, 20/*Price*/));
            Stock.Add(new Equipment("Book Of Malice", "Weapon", 0/*Extradamage*/, 0/*Defense*/, 10/*MagicPower*/, 0/*DefenseShread*/, 5/*LifeSteam*/,
                5/*ManaSteal*/,
                0/*HealthBonus*/,
                30/*ManaBonus*/,
                15/*ManaCost*/,
                0/*HealthCost*/, 0/*StaminaCost*/, 250/*Price*/));            
            Stock.Add(new Equipment("Armor Of Malice", "Armor", 0/*Extradamage*/, 10/*Defense*/, 5/*MagicPower*/, 0/*DefenseShread*/, 0/*LifeSteam*/,
                0/*ManaSteal*/,
                0/*HealthBonus*/,
                0/*ManaBonus*/,
                0/*ManaCost*/,
                0/*HealthCost*/, 5/*StaminaCost*/, 250/*Price*/));
            Stock.Add(new Equipment("Great Sword", "Weapon", 25/*Extradamage*/, 0/*Defense*/, 0/*MagicPower*/, 10/*DefenseShread*/, 0/*LifeSteam*/,
                0/*ManaSteal*/,
                0/*HealthBonus*/,
                0/*ManaBonus*/,
                0/*ManaCost*/,
                0/*HealthCost*/, 40/*StaminaCost*/, 250/*Price*/));
            Stock.Add(new Equipment("Crusaider Armor", "Armor", 0/*Extradamage*/, 25/*Defense*/, 0/*MagicPower*/, 0/*DefenseShread*/, 0/*LifeSteam*/,
                0/*ManaSteal*/,
                25/*HealthBonus*/,
                0/*ManaBonus*/,
                0/*ManaCost*/,
                0/*HealthCost*/, 0/*StaminaCost*/, 250/*Price*/));
        }

        public bool Buy(Character player, Equipment item)
        {
            if (player.Gold >= item.Price)
            {
                player.Gold -= item.Price;
                return true;
            }

            return false;
        }
    }
}
