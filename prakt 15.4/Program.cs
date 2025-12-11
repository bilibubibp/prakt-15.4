using System;

namespace Practice15
{
    public interface IAttacker
    {
        void Attack();
    }

    public interface IHealer
    {
        void Heal();
    }

    public class Warrior : IAttacker
    {
        public void Attack()
        {
            Console.WriteLine("Воин атакует мечом!");
        }
    }

    public class Mage : IAttacker, IHealer
    {
        public void Attack()
        {
            Console.WriteLine("Маг атакует магическим шаром!");
        }

        public void Heal()
        {
            Console.WriteLine("Маг исцеляет союзников!");
        }
    }

    class Program
    {
        static void Main()
        {
            IAttacker[] attackers = new IAttacker[2];
            attackers[0] = new Warrior();
            attackers[1] = new Mage();

            Console.WriteLine("Атакующие персонажи:");
            foreach (var attacker in attackers)
            {
                attacker.Attack();
            }

            Console.WriteLine("\nЛечащие персонажи:");
            foreach (var attacker in attackers)
            {
                if (attacker is IHealer healer)
                {
                    healer.Heal();
                }
            }

            Console.ReadLine();
        }
    }
}