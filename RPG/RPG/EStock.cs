using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    
    public class EShop
    {
        
        public List<Equipment> Stock = new List<Equipment>();

        public EShop()
        {
            Equipment upg = new Equipment("Chainmail Armor", "Armor",
              0/*Extradamage*/,
              7/*Defense*/,
              0/*MagicPower*/,
              0/*DefenseShread*/,
              0/*LifeSteam*/,
              0/*ManaSteal*/,
              0/*HealthBonus*/,
              0/*ManaBonus*/,
              0/*ManaCost*/,
              0/*HealthCost*/,
              0/*StaminaCost*/,
              0/*Price*/);
            Equipment upg2 = new Equipment("Iron Sword", "Weapon",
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
                 0/*Price*/);

        }

        
    }
}
