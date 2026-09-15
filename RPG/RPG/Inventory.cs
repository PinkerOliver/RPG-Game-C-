using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPG
{
    //oszinten ezt szimplabban meg oldottam mint gondoltam volna geci 😭
    public class Inventory
    {
        public List<Equipment> Items = new List<Equipment>();

        public void Add(Equipment item)
        {
            Items.Add(item);
        }

        public void Remove(Equipment item)
        {
            Items.Remove(item);
        }
    }
    public class EInventory
    {
        public List<Equipment> Items = new List<Equipment>();

        public void Add(Equipment item)
        {
            Items.Add(item);
        }

        public void Remove(Equipment item)
        {
            Items.Remove(item);
        }
    }
}
