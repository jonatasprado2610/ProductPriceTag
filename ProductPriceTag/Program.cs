using System;
using System.Globalization;
using System.Collections.Generic;
using ProductPriceTag.Entities;

namespace ProductPriceTag 
{

    class Program
    {
        static void Main (string[] args)
        {

          List <Product> lis = new List <Product> ();

            Console.Write("Enter the number of products: ");
            int n = int.Parse(Console.ReadLine());

            for(int i = 0; i < n; i++)
            {
                Console.WriteLine($"Product #{i+1} data:");
                Console.Write("Common, used or imported (c/u/i)?: ");
                char ch = char.Parse(Console.ReadLine());

                if(ch == 'i')
                {
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Price: ");
                    double price = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    Console.Write("Customs fee: ");
                    double custromFree = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                    lis.Add(new ImportedProduct(name, price, custromFree));
                }
                if(ch == 'c')
                {
                    Console.Write("Name: ");
                    string names = Console.ReadLine();
                    Console.Write("Price: ");
                    double price = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                    lis.Add(new Product(names, price));
                }
                if(ch == 'u')
                {
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Price: ");
                    double price = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    Console.WriteLine("Manufacture date (DD/MM/YYYY): ");
                    DateTime manufactureDate = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);

                    lis.Add(new UsedProduct(name, price, manufactureDate));
                }  
            }
            Console.WriteLine();
            Console.WriteLine("PRICE TAGS");

            foreach (Product product in lis)
            {
                Console.WriteLine(product.PriceTag());
            }

        }
    }


}