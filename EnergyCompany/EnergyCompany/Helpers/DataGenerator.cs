using System;
using EnergyCompany.Models;

namespace EnergyCompany.Helpers
{
    public static class DataGenerator
    {
        private static readonly string[] Streets =
            { "Ленина", "Гагарина", "Пушкина", "Советская", "Мира", "Кирова", "Чехова" };
        private static readonly string[] Owners =
            { "Иванов И.И.", "Петров П.П.", "Сидоров С.С.", "Козлов К.К.",
              "Новиков Н.Н.", "Смирнов С.С.", "Волков В.В." };
        public static ElectricMeter GenerateMeter(int index)
        {
            return new ElectricMeter(
                number: 1000 + index,
                address: $"ул. {Streets[index % Streets.Length]}, д. {index + 1}, кв. {index % 10 + 1}",
                readings: 1000 + (index * 150.5),
                verificationDate: DateTime.Now.AddYears(-(index % 5)),
                owner: Owners[index % Owners.Length]
            );
        }
        public static ElectricMeter GenerateCustomMeter(int number, string address, string owner)
        {
            return new ElectricMeter(
                number: number,
                address: address,
                readings: 0,
                verificationDate: DateTime.Now,
                owner: owner
            );
        }
    }
}