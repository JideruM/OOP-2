using System;

namespace OOP_2
{
    internal class Phone
    {
        private string brand;
        private int batteryLevel;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public int BatteryLevel
        {
            get { return batteryLevel; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    batteryLevel = value;
                }
                else
                {
                    Console.WriteLine("Заряд должен быть от 0 до 100!");
                }
            }
        }

        public Phone(string brand, int batteryLevel)
        {
            this.Brand = brand;
            this.BatteryLevel = batteryLevel; 
        }

        public void UsePhone()
        {
            Console.WriteLine($"Телефон {Brand}, уровень заряда {BatteryLevel}");
        }

        public void UsePhone1()
        {
            if (BatteryLevel >= 10)
            {
                BatteryLevel -= 10;
            }
            else
            {
                BatteryLevel = 0; 
            }
            Console.WriteLine($"Телефон {Brand}, уровень заряда {BatteryLevel}");
        }
    }
}
