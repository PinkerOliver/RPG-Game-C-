using RPG.Properties;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RPG
{//Valaki emlekeztessen hogy ne probaljak meg c#ba jatekot csinalni megegyszer mert geci le fogom tepni a fejemet
 //NEM A DESIGNRA MENTEM CSAK TANULTAM EZZEL!
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public Form1(SaveData save)
        {
            InitializeComponent();
            this.currentSave = save;

        }

        //-----------------Tobbi CS hasznalata------------------
        EnemyAI enemyAI;
        Inventory inventory = new Inventory();
        Shop shop = new Shop();
        EShop eshop = new EShop();
        EInventory EInventory = new EInventory();
        Character player;
        Character enemy;        
        private SaveData currentSave;
        
        SpellList SpellList = SpellList.Instance;
        
        //------------------------------------------------------
        private void SetButtons(bool enabled)
        {
            button1.Enabled = enabled;
            button3.Enabled = enabled;
            button5.Enabled = enabled;
            button6.Enabled = enabled;
        }
        public void Showstats()
        {
            listBox3.Items.Clear();
            listBox3.Items.Add("Player Stats:");
            listBox3.Items.Add("MaxHP: " + player.MaxHp);
            listBox3.Items.Add("Max Mana: " + player.MaxMana);
            listBox3.Items.Add("Max Stamina: " + player.MaxStamina);
            listBox3.Items.Add("Defense: " + player.TotalDefense);
            listBox3.Items.Add("Magic Power: " + player.BaseMagicPower);
            listBox3.Items.Add("Attack Power: " + player.TotalAttack);
            listBox3.Items.Add("Heal Power: " + player.HealPower);
            listBox3.Items.Add("Rest Power: " + player.RestPower);
                
        }
        private void Save()
        {
            using (var sw = new StreamWriter("savefile.txt"))
            {
                sw.WriteLine(player.Name);
                sw.WriteLine(player.HP);
                sw.WriteLine(player.Mana);
                sw.WriteLine(player.Stamina);
                sw.WriteLine(player.Gold);
                sw.WriteLine(player.Weapon != null ? player.Weapon.Name : "No Weapon");
                sw.WriteLine(player.Armor != null ? player.Armor.Name : "No Armor");
                sw.WriteLine(enemy.Name);
                sw.WriteLine(enemy.HP);
                sw.WriteLine(enemy.Mana);
                sw.WriteLine(enemy.Stamina);
                sw.WriteLine(enemy.Weapon != null ? enemy.Weapon.Name : "No Weapon");
                sw.WriteLine(enemy.Armor != null ? enemy.Armor.Name : "No Armor");
                sw.WriteLine(enemy.MaxHp);
                sw.WriteLine(enemy.MaxMana);
                sw.WriteLine(enemy.MaxStamina);

            }
            if (File.Exists("savefile.txt"))
            {
                MessageBox.Show("Game Saved!");
            }
        }
        private void Loader()
        {
            if (currentSave == null)
            {
                MessageBox.Show("No save loaded!");
                return;
            }

            player.Name = currentSave.CharacterName;
            player.HP = currentSave.CharacterHP;
            player.Mana = currentSave.CharacterMana;
            player.Stamina = currentSave.CharacterStamina;
            player.Gold = currentSave.CharacterGold;

            if (currentSave.CharacterWEP != "No Weapon")
            {
                player.Weapon =
                    shop.Stock.FirstOrDefault(x => x.Name == currentSave.CharacterWEP)
                    ?? inventory.Items.FirstOrDefault(x => x.Name == currentSave.CharacterWEP);
            }
            else
            {
                player.Weapon = null;
            }

            if (currentSave.CharacterARM != "No Armor")
            {
                player.Armor =
                    shop.Stock.FirstOrDefault(x => x.Name == currentSave.CharacterARM)
                    ?? inventory.Items.FirstOrDefault(x => x.Name == currentSave.CharacterARM);
            }
            else
            {
                player.Armor = null;
            }

            enemy.Name = currentSave.EnenmyName;

            enemy.HP = currentSave.EnemyHP;
            enemy.Mana = currentSave.EnemyMana;
            enemy.Stamina = currentSave.EnemyStamina;

            enemy.MaxHp = currentSave.EnemyMaxHP;
            enemy.MaxMana = currentSave.EnemyMaxMana;
            enemy.MaxStamina = currentSave.EnemyMaxStamina;

            if (currentSave.EnemyWEP != "No Weapon")
            {
                enemy.Weapon =
                    eshop.Stock.FirstOrDefault(x => x.Name == currentSave.EnemyWEP)
                    ?? EInventory.Items.FirstOrDefault(x => x.Name == currentSave.EnemyWEP);
            }
            else
            {
                enemy.Weapon = null;
            }

            if (currentSave.EnemyARM != "No Armor")
            {
                enemy.Armor =
                    eshop.Stock.FirstOrDefault(x => x.Name == currentSave.EnemyARM)
                    ?? EInventory.Items.FirstOrDefault(x => x.Name == currentSave.EnemyARM);
            }
            else
            {
                enemy.Armor = null;
            }

            UpdateUI();
        }
        public void UpdateUI()
        {
            label3.Text = "HP:" + player.HP;
            label4.Text = "HP:" + enemy.HP;
            label6.Text = "Mana:" + player.Mana;
            label7.Text = "Mana:" + enemy.Mana;
            label9.Text = "Stamina:" + player.Stamina;
            label10.Text = "Stamina:" + enemy.Stamina;
            label11.Text = "Gold:" + player.Gold;
            labelWeapon.Text =
            player.Weapon != null
            ? player.Weapon.Name
            : "No Weapon";
            labelArmor.Text =
                player.Armor != null
                ? player.Armor.Name
                : "No Armor";
            label12.Text =
                enemy.Weapon != null
                ? enemy.Weapon.Name
                : "No Weapon";
            label13.Text =
                enemy.Armor != null
                ? enemy.Armor.Name
                : "No Armor";
            Showstats();
        }
        private void LoadInventory()
        {
            listBox2.Items.Clear();          
           
            foreach (Equipment item in inventory.Items)
            {
                string displayName = item.Name;

                if (item == player.Armor)
                {
                    displayName += "  ⛊";   // Armor equipped
                }
                else if (item == player.Weapon)
                {
                    displayName += "  ⚔";   // Weapon equipped
                }

                listBox2.Items.Add(displayName);
            }
        }
        private void LoadShop()
        {
            listBox1.Items.Clear();
            //For each ciklus :3
            foreach (Equipment item in shop.Stock)
            {
                listBox1.Items.Add(
                    item.Name +
                    " | ATK +" + item.ExtraDamage +
                    " | DEF +" + item.Defense +
                    " | " + item.Price + " Gold"
                );
            }
        }
        private void Buy(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;

            if (index == -1)
            {
                MessageBox.Show("Select an item!");
                return;
            }

            Equipment item = shop.Stock[index];

            if (shop.Buy(player, item))
            {
                inventory.Add(item);
                shop.Stock.Remove(item);
                MessageBox.Show("Bought " + item.Name);
                LoadShop();
                LoadInventory();
                UpdateUI();
            }
            else
            {
                MessageBox.Show("Not enough gold!");
            }
        }
        private void Equip(object sender, EventArgs e)
        {
            int index = listBox2.SelectedIndex;
            
            if (index == -1)//NE LEGYEN NULL LEGYSZI, CRASHELNI FOG 🥵
            {
                MessageBox.Show("Select equipment!");
                return;
            }

            Equipment item = inventory.Items[index];

            if (item.Slot == "Weapon")
            {
                if (player.Weapon != null)//E nelkul ha nem volt armorod crashelt :(
                    if (player.Weapon.Name == item.Name)
                    {
                        MessageBox.Show("Already equipped!");
                        return;
                    }
                player.Weapon = item;
            }
            else if (item.Slot == "Armor")
            {
                if (player.Armor != null)
                    if (player.Armor.Name == item.Name) 
                    {
                        MessageBox.Show("Already equipped!");
                        return;
                    }
                player.Armor = item;
            }

            MessageBox.Show("Equipped " + item.Name);
            LoadInventory();
            UpdateUI();
        }
     
        public void StartGear() 
        {
            Equipment startweapon = new Equipment("Wooden Stick", "Weapon", 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 20, 0);
            Equipment startArmor = new Equipment("Leather Armor", "Armor", 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0);
            Equipment eswep = new Equipment("Rusty Sword", "Weapon", 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 20, 0);
            EInventory.Add(eswep);
            EInventory.Add(startArmor);
            eshop.Stock.Add(eswep);
            eshop.Stock.Add(startArmor);
            inventory.Items.Add(startArmor);
            inventory.Items.Add(startweapon);
            player.Weapon = startweapon;
            player.Armor = startArmor;            
            enemy.Armor = startArmor;
            enemy.Weapon = eswep;          
        }
        /*public void spells()
        {
            Spells fireball = new Spells()
            {
                SpellName = "Fireball",
                SpellDamage = 20,
                SpellManaCost = 15,
                SpellHPHeal = 0,
                IsTrueDamage = false,
                SpellStaminaCost = 0,
                SpellType = "Attack"
            };
            Spells = fireball;
            Spells Light = new Spells()
            {
                SpellName = "Light",
                SpellDamage = 25,
                SpellManaCost = 25,
                SpellHPHeal = 0,
                IsTrueDamage = true,
                SpellStaminaCost = 0,
                SpellType = "Attack"
            };
        }*/
        public void Form1_Load(object sender, EventArgs e)
        {
            //spells();
            
            listBox1.Enabled = false;
            listBox1.Visible = false;
            listBox2.Visible = false;
            button9.Visible = false;
            player = new Character(
                "Player"/*Name*/, 
                100/*HP*/,
                100/*Mana*/,
                15/*Attackpw*/,
                15/*Healpw*/,
                30/*Restpower*/,
                100/*Maxhp*/,
                100/*MaxMana*/,
                100/*Stamina*/,
                100/*MaxStamina*/,
                15/*StaminaRestPower*/,
                0/*ExtraDamage*/,
                1000/*Gold*/,
                0/*StartGold*/,
                5/*BaseDefense*/,               
                0/*BaseMagicPower*/,
                0/*Defense*/
                );
            enemy = new Character(
                "Enemy"/*Name*/,
                100/*HP*/,
                100/*Mana*/,
                15/*Attackpw*/,
                15/*Healpw*/,
                30/*Restpower*/,
                100/*Maxhp*/,
                100/*MaxMana*/,
                100/*Stamina*/,
                100/*MaxStamina*/,
                15/*StaminaRestPower*/,
                0/*ExtraDamage*/,
                0/*Gold*/,
                0/*StartGold*/,
                5/*BaseDefense*/,
                0/*BaseMagicPower*/,
                0/*Defense*/                
                );
            enemyAI = new EnemyAI(player, enemy);
            StartGear();
            UpdateUI();
        }
        
        

        //ehes vagyok
        bool playerTurn = true;
        //playerTurn = true;
        bool isDefending = false;
        bool isEnemyDefending = false;      
        private void ResetDEF()
        {
            isDefending = false;
            isEnemyDefending = false;
        }
        private void EnemyAttack()
        {
            int dmg = enemy.TotalAttack;

            if (isDefending)
                dmg /= 2;

            player.HP -= Math.Max(dmg - Math.Max(player.TotalDefense - enemy.Weapon.DefenseShread, 0),1);
            enemy.Stamina -= Math.Max(0, enemy.Weapon.StaminaCost);
            enemy.Mana -= Math.Max(0, enemy.Weapon.ManaCost);

            ResetDEF();
        }
        private void EnemyHeal()
        {
            if (enemy.Mana >= 10)
            {
                enemy.HP = Math.Min(enemy.HP + enemy.HealPower, enemy.MaxHp);
                enemy.Mana -= 10;
                ResetDEF();
            }

        }
        private void EnemyRest()
        {
            enemy.Mana = Math.Min(enemy.Mana + enemy.RestPower, enemy.MaxMana);
            enemy.Stamina = Math.Min(enemy.Stamina + enemy.StaminaRestPower, enemy.MaxStamina);
            ResetDEF();
        }
        private void ExecuteAction(EnemyAI.EnemyAction action)//GECI ISKOLABA NEM MENT EZ DE ITT OLYAN PERFECT
        {
            switch (action)
            {
                case EnemyAI.EnemyAction.Attack:
                    EnemyAttack();
                    break;

                case EnemyAI.EnemyAction.Heal:
                    EnemyHeal();
                    break;

                case EnemyAI.EnemyAction.Rest:
                    EnemyRest();
                    break;

                case EnemyAI.EnemyAction.Defend:
                    isEnemyDefending = true;
                    break;
            }
        }
        
        public void enemylevelup()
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
            
            enemy.MaxHp = 120;
            enemy.MaxMana = 120;
            enemy.AttackPower += 4;
            enemy.HealPower += 4;
            enemy.RestPower += 5;
            enemy.StaminaRestPower += 5;
            enemy.Defense += 3;
            enemy.BaseDefense += 3;
            
            enemy.Weapon = upg2;
            enemy.Armor = upg;
            
        }
        bool Enemy1Defeaded = false;
        private void GrantRewards()
        {
            int randomGold = new Random().Next(15, 60);
            MessageBox.Show("Enemy Defeated! You earned " + randomGold + " gold!", "Enemy Felled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            player.Gold += randomGold;
            player.HP = Math.Min(player.HP + 20, player.MaxHp);
            player.Mana = Math.Min(player.Mana + 20, player.MaxMana);

            if (!Enemy1Defeaded)
            {
                Enemy1Defeaded = true;
                enemylevelup();
                shop.Stock.Add(new Equipment("Steel Sword", "Weapon",
                 20/*Extradamage*/
                 , 0/*Defense*/,
                 0/*MagicPower*/,
                 0/*DefenseShread*/,
                 0/*LifeSteam*/,
                 0/*ManaSteal*/,
                 0/*HealthBonus*/,
                 0/*ManaBonus*/,
                 0/*ManaCost*/,
                 0/*HealthCost*/,
                 30/*StaminaCost*/,
                 150/*Price*/));
            }

        }

        private void ResetEnemy()
        {
            enemy.HP = enemy.MaxHp;
            enemy.Mana = enemy.MaxMana;
            enemy.Stamina = enemy.MaxStamina;
            ResetDEF();
        }

        private async Task EnemyDeathSequence()
        {
            label8.Text = "Some rest and resources for you traveler...";
            await Task.Delay(2000);
            label8.Text = "You're next foe is approaching... in 3";
            await Task.Delay(1000);
            label8.Text = "You're next foe is approaching... in 2";
            await Task.Delay(1000);
            label8.Text = "You're next foe is approaching... in 1";
            await Task.Delay(1000);
            label8.Text = "A new foe approaches!!";
        }
        public async Task EnemyDeath()
        {
            GrantRewards();            
            await EnemyDeathSequence();
            ResetEnemy();            
            UpdateUI();
        }
        public void PlayerDeath()
        {
            DialogResult diag = MessageBox.Show("You Died!, Retry?", "Defeat", MessageBoxButtons.RetryCancel, MessageBoxIcon.Exclamation);
            if (diag == DialogResult.Retry)
            {
                enemy.HP = enemy.MaxHp;
                enemy.Mana = enemy.MaxMana;
                enemy.Stamina = enemy.MaxStamina;
                player.HP = player.MaxHp;
                player.Mana = player.MaxMana;
                player.Stamina = player.MaxStamina;
                label3.Text = "HP:" + player.HP;
                label4.Text = "HP:" + enemy.HP;
                label6.Text = "Mana:" + player.Mana;
                label7.Text = "Mana:" + enemy.Mana;
                playerTurn = true;
                ResetDEF();
                UpdateUI();
                

            }
            else
            {
                Application.Exit();
            }
        }
        public async Task EnemyDeathCheck()
        {
            if (enemy.HP <= 0)
            {
                
                await EnemyDeath();
                playerTurn=true;
                UpdateUI();
            }
        }
        public void PlayerDeathCheck()
        {
            if (player.HP <= 0)
            {
                PlayerDeath();
                UpdateUI();
            }
        }
        /*public void deathCheck()
        {
            if (enemy.HP <= 0)
            {
                EnemyDeath();
                UpdateUI();
            }
            //10,2,4,7 
            régi nem hasznalt kód, itt hagyon mert miert ne bleh
            if (player.HP <= 0)
            {
                PlayerDeath();
            }
        }*/
        private void ShowAction(EnemyAI.EnemyAction action)
        {
            switch (action)
            {
                case EnemyAI.EnemyAction.Attack:
                    label8.Text = "Enemy attacks!";
                    break;

                case EnemyAI.EnemyAction.Heal:
                    label8.Text = "Enemy heals!";
                    break;

                case EnemyAI.EnemyAction.Rest:
                    label8.Text = "Enemy rests!";
                    break;

                case EnemyAI.EnemyAction.Defend:
                    label8.Text = "Enemy defends!";
                    break;
            }
        }
        
        private void EndTurn()
        {
            playerTurn = true;
            label5.Text = "Player's Turn";
            SetButtons(true);
        }

        public async Task EnemyTurn()
        {            
            if (playerTurn) return;
            SetButtons(false);
            label8.Text = "Thinking...";
            await Task.Delay(1200);
            EnemyAI.EnemyAction action = enemyAI.Decide();
            ShowAction(action);
            await Task.Delay(1000);
            ExecuteAction(action);
            UpdateUI();
            PlayerDeathCheck();
            EndTurn();
        }
        public string ResourceType()
        {
            if (player.Weapon.StaminaCost > 0)
                return "stamina";
            else if (player.Weapon.ManaCost > 0)
                return "mana";
            else
                return "stamina";
        }



        private void PlayerAttack() {             
            string Resource = ResourceType();
            if (Resource == "stamina")
            {
                if (player.Stamina < player.Weapon.StaminaCost)
                {
                    MessageBox.Show("Not enough stamina to attack!");
                    return;
                }
            }
            else if (Resource == "mana")
            {
                if (player.Mana < player.Weapon.ManaCost)
                {
                    MessageBox.Show("Not enough mana to attack!");
                    return;
                }
            }
            int dmg = Math.Max(0, player.TotalAttack - Math.Max(enemy.TotalDefense - player.Weapon.DefenseShread, 0));
            if (isEnemyDefending) { dmg = dmg / 2; }//felezi a damaget ha defendkurva anyád
            enemy.HP -= dmg;
            if (player.Weapon != null)
            {
                player.Mana -= Math.Max(player.Weapon.ManaCost, 0);
                player.Mana += Math.Min(player.Weapon.ManaSteal, player.MaxMana);
                player.Stamina -= Math.Max(player.Weapon.StaminaCost, 0);
                player.HP = Math.Min(player.HP - player.Weapon.HealthCost, player.MaxHp);
                player.HP = Math.Min(player.HP + player.Weapon.LifeSteal, player.MaxHp);
            }
            else
            {
                player.Stamina -= Math.Max(15, 0);
            }
        }
        public async Task Attack()
        {
            if (playerTurn == true)
            {
                PlayerAttack();
                //MI A KURVA ANYAM AZ HOGY NEM LETEZIK GECI mar tudom mi volt a baj :D
                playerTurn = false;
                ResetDEF();
                UpdateUI();
                await EnemyDeathCheck();
                //KURVA ANYAD
                if (enemy.HP > 0)
                    await EnemyTurn();//Async cascade vége           
            }
            else
            {
                MessageBox.Show("It's not your turn!");
            }
        }
           
        private async Task PlayerHeal()
        {
            if (playerTurn == true)
            {
                if (player.Mana >= 10 && player.HP < player.MaxHp)
                {
                    player.HP = Math.Min(player.HP + player.HealPower, player.MaxHp);
                    player.Mana -= 10;

                    playerTurn = false;

                    ResetDEF();
                    UpdateUI();
                    await EnemyTurn();
                }
                else
                {
                    MessageBox.Show("Not enough mana to heal! Or full hp!");
                }

            }
            else
            {
                MessageBox.Show("It's not your turn!");
            }
        }
       
        private async Task PlayerRest()
        {
            if (playerTurn == true)
            {
                player.Stamina = Math.Min(player.Stamina + player.StaminaRestPower, player.MaxStamina);
                player.Mana = Math.Min(player.Mana + player.RestPower, player.MaxMana);

                playerTurn = false;


                ResetDEF();
                UpdateUI();
                await EnemyTurn();
            }
            else
            {
                MessageBox.Show("It's not your turn!");
            }
        }
        
        private async Task PlayerDefend()
        {
            if (playerTurn == true)
            {
                isDefending = true;
                isEnemyDefending = false;
                playerTurn = false;
                UpdateUI();
                await EnemyTurn();
            }
            else
            {
                MessageBox.Show("It's not your turn!");
            }
        }
       



        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to quit", "Quit Game", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                
                Application.Exit();
            }
        }
                
        private void button2_Click(object sender, EventArgs e)
        {
            //shop button
            if (listBox1.Enabled == false)
            {
                listBox1.Enabled = true;
                listBox1.Visible = true;
                LoadShop();
                button7.Show();
            }
            else if (listBox1.Enabled == true)
            {
                listBox1.Enabled = false;
                listBox1.Visible = false;
                button7.Hide();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Buy(sender, e);
            //buy button
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //Inventory button
            if (listBox2.Enabled == false)
            {
                listBox2.Enabled = true;
                listBox2.Visible = true;
                button9.Visible = true;
            }
            else if (listBox2.Enabled == true)
            {
                listBox2.Enabled = false;
                listBox2.Visible = false;
                button9.Visible = false;
            }
            LoadInventory();
        }
        private async void button6_Click(object sender, EventArgs e) => await PlayerDefend();
        private async void button5_Click(object sender, EventArgs e) => await PlayerRest();
        private async void button3_Click(object sender, EventArgs e) => await PlayerHeal();
        public async void button1_Click(object sender, EventArgs e) => await Attack();
        private void button9_Click(object sender, EventArgs e) => Equip(sender, e);
        private void button10_Click(object sender, EventArgs e) => Loader();      
        private void button11_Click(object sender, EventArgs e) => Save();
        private void button12_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();

            form.ShowDialog();
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private async Task CastSpell()
        {
            if (playerTurn)
            {
                string spellname = comboBox1.SelectedItem?.ToString();
                var spell = SpellList.Spells.FirstOrDefault(s => s.SpellName == spellname);
                int dmg = 0;
                if (spell == null)
                    return;
                if (player.HP == player.MaxHp && spell.SpellType.Equals("Defensive", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("You're already max HP!!");
                    return;
                }
                if (player.Mana < spell.SpellManaCost || player.Stamina < spell.SpellStaminaCost)
                {
                    MessageBox.Show("Not enough mana or stamina!");
                    return;
                }
                if (spell.IsTrueDamage)
                {
                    dmg = spell.SpellDamage;
                }
                else
                {
                    dmg = Math.Max(0, spell.SpellDamage - Math.Max(enemy.TotalDefense, 0));
                }
                player.Mana = Math.Max(player.Mana - spell.SpellManaCost, 0);
                player.Stamina = Math.Max(player.Stamina - spell.SpellStaminaCost, 0);
                player.HP = Math.Min(player.HP + spell.SpellHPHeal, player.MaxHp);
                enemy.HP -= dmg;
                UpdateUI();
                await EnemyDeathCheck();
                if (enemy.HP>0)
                {
                    playerTurn = false;
                    await EnemyTurn();
                }
               
                
            }
            else
            {
                MessageBox.Show("It's not your turn!");
            }

        }
        

        private async void button14_Click(object sender, EventArgs e) => await CastSpell();
        
    }
}
