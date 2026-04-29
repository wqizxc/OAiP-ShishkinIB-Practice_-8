using System;

namespace EnergyCompany.Models
{

    public class ElectricMeter : IComparable<ElectricMeter>
    {
        public int Number { get; set; }         
        public string Address { get; set; }         
        public double Readings { get; set; }        
        public DateTime VerificationDate { get; set; } 
        public string Owner { get; set; }            

        public ElectricMeter(int number, string address, double readings,
            DateTime verificationDate, string owner)
        {
            Number = number;
            Address = address;
            Readings = readings;
            VerificationDate = verificationDate;
            Owner = owner;
        }

        public override string ToString()
        {
            return $"№{Number} | {Address} | {Readings:F2} кВт·ч | " +
                   $"Поверка: {VerificationDate:dd.MM.yyyy} | {Owner}";
        }
        public int CompareTo(ElectricMeter other)
        {
            if (other == null) return 1;
            return Readings.CompareTo(other.Readings);
        }
    }
}