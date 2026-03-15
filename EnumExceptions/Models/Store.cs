using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnumExceptions.Models
{
    public class Store
    {
        public Product[] Products = new Product[0];

        public void AddProduct(Product product)
        {
            Product[] newProducts = new Product[Products.Length + 1];

            for (int i = 0; i < Products.Length; i++)
            {
                newProducts[i] = Products[i];
            }

            newProducts[Products.Length] = product;
            Products = newProducts;
        }

        public void RemoveProductByNo(int no)
        {
            int count = 0;

            foreach (var item in Products)
            {
                if (item.No != no)
                    count++;
            }

            Product[] newProducts = new Product[count];
            int index = 0;

            foreach (var item in Products)
            {
                if (item.No != no)
                {
                    newProducts[index] = item;
                    index++;
                }
            }

            Products = newProducts;
        }

        public Product GetProduct(int? no)
        {
            if (no == null)
                return null;

            foreach (var item in Products)
            {
                if (item.No == no)
                    return item;
            }

            return null;
        }

        public Product[] FilterProductsByType(ProductType type)
        {
            int count = 0;

            foreach (var item in Products)
            {
                if (item.Type == type)
                    count++;
            }

            Product[] result = new Product[count];
            int index = 0;

            foreach (var item in Products)
            {
                if (item.Type == type)
                {
                    result[index] = item;
                    index++;
                }
            }

            return result;
        }
    }
}
