using EnumExceptions.Models;

namespace EnumExceptions
{
    internal class Program
    {
        static void Main()
        {
            Store store = new Store();

            while (true)
            {
                Console.WriteLine("1-Product elave et");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Price: ");
                    double price = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Type (0 ,1 ,2, 3): ");
                    int type = Convert.ToInt32(Console.ReadLine());

                    try
                    {
                        store.AddProduct(new Product(name, price, (ProductType)type));
                        Console.WriteLine("Elave edildi");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                else if (choice == "2")
                {
                    Console.Write("Type daxil edin: ");
                    int type = Convert.ToInt32(Console.ReadLine());

                    var products = store.FilterProductsByType((ProductType)type);

                    foreach (var p in products)
                        Console.WriteLine($"{p.No} {p.Name} {p.Price}");
                }

                else if (choice == "0")
                    break;
            }
        }
    }
}
