using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
   public class Spells
   {
        public string SpellName { get; set; }
        public int SpellDamage { get; set; }
        public int SpellManaCost { get; set; }
        public int SpellHPHeal { get; set; }
        public bool IsTrueDamage { get; set; }
        public int SpellStaminaCost { get; set; }
        public string SpellType { get; set; }
   }
    public sealed class SpellList
    {
        private static readonly SpellList instance = new SpellList();
        public List<Spells> Spells { get; private set; }
        private SpellList()
        {
            Spells = new List<Spells>
            {
                new Spells { SpellName = "Fireball", SpellDamage = 30, SpellManaCost = 20, IsTrueDamage = false, SpellStaminaCost = 10, SpellType = "Offensive" },
                new Spells { SpellName = "Ice Spike", SpellDamage = 25, SpellManaCost = 15, IsTrueDamage = false, SpellStaminaCost = 8, SpellType = "Offensive" },
                new Spells { SpellName = "Lightning Bolt", SpellDamage = 35, SpellManaCost = 25, IsTrueDamage = false, SpellStaminaCost = 12, SpellType = "Offensive" },
                new Spells { SpellName = "Heal", SpellHPHeal = 40, SpellManaCost = 30, IsTrueDamage = false, SpellStaminaCost = 10, SpellType = "Defensive" },
                new Spells { SpellName = "Greater Heal", SpellHPHeal = 60, SpellManaCost = 50, IsTrueDamage = false, SpellStaminaCost = 15, SpellType = "Defensive" },
                new Spells { SpellName = "True cleave", SpellDamage = 20, SpellManaCost = 15, IsTrueDamage = true, SpellStaminaCost = 10, SpellType = "Offensive" }
            };
        }
        public static SpellList Instance
        {
            get { return instance; }
        }
    }
}
