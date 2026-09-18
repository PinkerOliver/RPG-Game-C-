using System;

namespace RPG
{
    //gecis faszom az az enum mire rajottem hogy hogy kell hasznalni geci kopogott a fejem mint egy harang bazdmeg ALL HEIL BENJAMIN NETENJAHU
    internal class EnemyAI
    {
        public enum EnemyAction
        {
            Attack,
            Heal,
            Rest,
            Defend
        }

        private Character player;
        private Character enemy;
        private Random rand = new Random();

        public EnemyAI(Character player, Character enemy)
        {
            this.player = player;
            this.enemy = enemy;
        }

        public EnemyAction Decide()
        {
            if (enemy.HP >= enemy.MaxHp)
            {
                return EnemyAction.Attack;
            }

            if (enemy.HP <= 20 && enemy.Mana >= 10)
                return EnemyAction.Heal;

            if (enemy.Stamina < enemy.Weapon.StaminaCost)
                return EnemyAction.Rest;

            if (enemy.Mana < enemy.Weapon.ManaCost)
                return EnemyAction.Rest;


            if (player.HP <= enemy.AttackPower - player.TotalDefense)
                return EnemyAction.Attack;
            if(enemy.Mana >= enemy.MaxMana && enemy.Stamina >= enemy.MaxStamina)
            {
                int roll2 = rand.Next(3);
                if (roll2 == 0) return EnemyAction.Heal;
                if (roll2 == 1) return EnemyAction.Attack;
                if (roll2 == 2) return EnemyAction.Defend;
                return EnemyAction.Attack; 
            }
            
            int roll = rand.Next(5);

            if (roll == 0) return EnemyAction.Heal;
            if (roll == 1) return EnemyAction.Rest;
            if (roll == 2) return EnemyAction.Defend;
            if (roll == 3) return EnemyAction.Attack;
            if (roll == 4) return EnemyAction.Attack;
            return EnemyAction.Attack; // 60%
        }
    }
}