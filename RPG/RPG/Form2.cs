using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RPG
{
    
    public partial class Form2 : Form
    {
        private SaveData currentSave;
        public Form2()
        {
            InitializeComponent();
        }
        
        string connStr = "server=localhost;user=root;database=rpg;port=3306;password=;";
        private void Form2_Load(object sender, EventArgs e)
        {

        }
        private List<SaveData> Loginload()
        {
            try
            {
                List<SaveData> saves = new List<SaveData>();

                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string sql = @"SELECT Username,
                              Password,
                              charname,
                              CharacterHP,
                              CharacterMana,
                              CharacterStamina,
                              CharacterGold,
                              CharacterWEP,
                              CharacterARM,
                              EnemyMaxHP,
                              EnemyMaxMana,
                              EnemyMaxStamina,
                              EnenmyName,
                              EnemyHP,
                              EnemyMana,
                              EnemyStamina,
                              EnemyWEP,
                              EnemyARM
                                FROM saves";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SaveData save = new SaveData()
                            {
                                UserName = reader["Username"].ToString(),
                                UserPassword = reader["Password"].ToString(),
                                CharacterName = reader["charname"].ToString(),

                                CharacterHP = Convert.ToInt32(reader["CharacterHP"]),
                                CharacterMana = Convert.ToInt32(reader["CharacterMana"]),
                                CharacterStamina = Convert.ToInt32(reader["CharacterStamina"]),
                                CharacterGold = Convert.ToInt32(reader["CharacterGold"]),

                                CharacterWEP = reader["CharacterWEP"].ToString(),
                                CharacterARM = reader["CharacterARM"].ToString(),

                                EnemyMaxHP = Convert.ToInt32(reader["EnemyMaxHP"]),
                                EnemyMaxMana = Convert.ToInt32(reader["EnemyMaxMana"]),
                                EnemyMaxStamina = Convert.ToInt32(reader["EnemyMaxStamina"]),

                                EnenmyName = reader["EnenmyName"].ToString(),

                                EnemyHP = Convert.ToInt32(reader["EnemyHP"]),
                                EnemyMana = Convert.ToInt32(reader["EnemyMana"]),
                                EnemyStamina = Convert.ToInt32(reader["EnemyStamina"]),

                                EnemyWEP = reader["EnemyWEP"].ToString(),
                                EnemyARM = reader["EnemyARM"].ToString()
                            };

                            saves.Add(save);
                        }
                    }
                }
                
                
                return saves;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                throw;
            }
            
        }
        private Form1 previousForm;

        public Form2(Form1 caller)
        {
            InitializeComponent();
            previousForm = caller;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string user = textBox1.Text;
            string pass = textBox2.Text;

            List<SaveData> adatok = Loginload();

            foreach (SaveData save in adatok)
            {
                if (save.UserName == user &&
                    save.UserPassword == pass)
                {
                    Form1 game = new Form1(save);

                    currentSave = save;
                    game.Show();
                    previousForm?.Close();
                    this.Hide();
                    MessageBox.Show("Login successful");
                    return;
                }
            }

            MessageBox.Show("Wrong username or password");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
