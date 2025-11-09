using System;

namespace Praktika15
{
    //задание 1
    interface IWorkable
    {
        void Work();
    }
    interface IRechargeable
    {
        void Charge();
    }
    class Robot : IWorkable, IRechargeable
    {
        public string Name { get; set; }
        public int Energy { get; set; }
        public Robot(string name, int energy)
        {
            Name = name;
            Energy = energy;
        }

        public void Work()
        {
            if (Energy - 20 < 0) Energy = 0;
            else Energy -= 20;
            Console.WriteLine($"{Name} работает, уровень энергии: {Energy}");
        }
        public void Charge()
        {
            if (Energy + 50 > 100) Energy = 100;
            else Energy += 50;
            Console.WriteLine($"{Name} заряжается, уровень энергии: {Energy}");
        }
    }

    //задание 2
    interface ISwitch
    {
        void TurnOn();
        void TurnOff();
        void Info();
    }
    interface ISetLevel
    {
        void SetLevel(int level);
    }
    class Lamp : ISwitch, ISetLevel
    {
        private int level;
        public int Level { get; }
        public void TurnOn() { level = 100; }
        public void TurnOff() { level = 0; }
        public void SetLevel(int level) 
        {
            if (level < 0) this.level = 0;
            else if (level > 100) this.level = 100;
            else this.level = level;
        }
        public void Info() { Console.WriteLine($"Уровень лампы: {level}"); }
    }
    class Ventilator : ISwitch
    {
        public int Level { get; set; }
        public void TurnOn() { Level = 100; }
        public void TurnOff() { Level = 0; }
        public void Info() { Console.WriteLine($"Уровень вентилятора: {Level}"); }
    }

    //задание 3
    interface IGetterPrice
    {
        double GetPrice();
    }
    interface IGetterWarranty
    {
        int GetWarranty(); 
    }
    class Phone : IGetterPrice, IGetterWarranty
    {
        private double price;
        private int warranty;
        public Phone(double price, int warranty)
        {
            this.price = price;
            this.warranty = warranty;
        }
        public double GetPrice() => price;
        public int GetWarranty() => warranty;
    }
    class Laptop : IGetterPrice
    {
        private double price;
        public Laptop(double price)
        {
            this.price= price;
        }
        public double GetPrice() => price;
    }

    //задание 4
    interface IAttacker
    {
        void Attack();
    }
    interface IHealer
    {
        void Heal();
    }
    class Warrior : IAttacker
    {
        public void Attack() { Console.WriteLine("Воин атакует!"); }
    }
    class Mage : IAttacker, IHealer
    {
        public void Attack() { Console.WriteLine("Маг атакует!"); }
        public void Heal() { Console.WriteLine("Маг хилит!"); }
    }

    //задание 5
    interface IBankAccount
    {
        void Deposit(double amount);
        void Withdraw(double amount);
    }
    interface ITransfer
    {
        void Transfer(BankAccount bankAccount, double amount);
    }
    class BankAccount :  ITransfer, IBankAccount
    {
        public double Balance { get; set; }
        public BankAccount(int balance)
        {
            Balance = balance;
        }
        public void Deposit(double amount)
        {
            Balance += amount;
            Console.WriteLine($"Вы положили {amount} рублей на счёт");
        }
        public void Withdraw(double amount)
        {
            if (Balance < amount) Console.WriteLine("На счету не достаточно средств");
            else
            {
                Balance -= amount;
                Console.WriteLine($"Вы сняли {amount} рублей со счёта");
            }
        }
        public void Transfer(BankAccount bankAccount, double amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                bankAccount.Balance += amount;
            }
            else Console.WriteLine("На счету недостаточно средств");
        }
        public void CheckBalance()
        {
            if (Balance > 0) Console.WriteLine("На счету хватает средств");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //задание 1
            Robot robot = new Robot("Робот3000", 60);
            robot.Work();
            robot.Charge();
            robot.Work();
            Console.WriteLine();

            //задание 2
            ISwitch[] a = { new Lamp(), new Ventilator() };
            foreach (ISwitch item in a)
            {
                item.TurnOn();
                item.Info();
                item.TurnOff();
                item.Info();
            }
            Lamp lamp = new Lamp();
            lamp.SetLevel(30);
            lamp.Info();
            Console.WriteLine();

            //задание 3
            Phone phone = new Phone(15000, 6);
            Laptop laptop = new Laptop(50000);
            Console.WriteLine($"Общая стоимость: {phone.GetPrice() + laptop.GetPrice()}");
            Console.WriteLine($"Гарантия на телефон: {phone.GetWarranty()}");
            Console.WriteLine();

            //задание 4
            Warrior warrior = new Warrior();
            Mage mage = new Mage();
            IAttacker[] attackers = { warrior, mage };
            foreach (IAttacker attacker in attackers)
            {
                attacker.Attack();
            }
            mage.Heal();
            Console.WriteLine();

            //задание 5
            BankAccount[] accs = { new BankAccount(4000), new BankAccount(3000) };
            for (int i = 0; i < accs.Length; i++)
            {
                Console.WriteLine($"Баланс {i+1} аккаунта: {accs[i].Balance}");
            }
            accs[0].Transfer(accs[1], 2000);
            for (int i = 0; i < accs.Length; i++)
            {
                Console.WriteLine($"Баланс {i + 1} аккаунта: {accs[i].Balance}");
            }
            Console.ReadLine();
        }
    }
}
