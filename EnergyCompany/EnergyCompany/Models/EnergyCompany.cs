using EnergyCompany.Collections;

namespace EnergyCompany.Models
{
    public class EnergyCompany
    {
        public string Name { get; set; }
        public MyList<ElectricMeter> Meters { get; set; }

        public EnergyCompany(string name)
        {
            Name = name;
            Meters = new MyList<ElectricMeter>();
        }

        public override string ToString()
        {
            return $"Энергокомпания: {Name} | Счётчиков: {Meters.Count}";
        }
    }
}