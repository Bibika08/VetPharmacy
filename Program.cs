using System;
using System.Collections.Generic;

namespace VetPharmacy
{
    internal class Program
    {
        class Product
        {
            public string Name { get; set; }
            public string Category { get; set; }
            public double Price { get; set; }
            public string Dosage { get; set; }
            public string Description { get; set; }

            public Product(string name, string category, double price, string dosage, string description)
            {
                Name = name;
                Category = category;
                Price = price;
                Dosage = dosage;
                Description = description;
            }

            public void Print()
            {
                Console.WriteLine($"{Name}\t{Category}\t{Price}\t{Dosage}\t{Description}");
            }
        }

        static void Main(string[] args)
        {
            List<Product> products = new List<Product>()
            {
                new Product("Празицид", "Лекарство", 150, "1 таблетка на 10 кг", "Против глистов для собак"),
                new Product("Байтрил", "Антибиотик", 230, "1 мл на 10 кг", "Антибактериальное средство"),
                new Product("Canvit Senior", "Витамины", 480, "1 таблетка в день", "Поддержка суставов"),
                new Product("Felvit", "Минеральная добавка", 350, "1 ч.л. в корм", "Для укрепления костей"),
                new Product("Nutri Plus Gel", "Добавка", 550, "1 см геля на 5 кг", "Повышает аппетит"),
                new Product("Ошейник от блох", "Аксессуар", 250, "Носить 30 дней", "Защита от паразитов"),
                new Product("Поводок кожаный", "Аксессуар", 600, "Использовать при прогулке", "Прочный поводок"),
                new Product("Миска металлическая", "Аксессуар", 200, "Без дозировки", "Для корма и воды"),
                new Product("Игрушка 'Мячик'", "Игрушка", 120, "Играть 10 мин", "Резиновый мяч"),
                new Product("Omega Pet Oil", "Добавка", 800, "1 ч.л. в день", "Для шерсти и кожи")
            };

            Console.WriteLine("Введите категорию для поиска:");
            string categoryFilter = Console.ReadLine();

            Console.WriteLine();

            foreach (var product in products)
            {
                if (product.Category.ToLower() == categoryFilter.ToLower())
                {
                    product.Print();
                }
            }

            Console.ReadLine();
        }
    }
}
