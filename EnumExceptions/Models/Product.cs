using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EnumExceptions.Models
{
    public class Product
    {
        private static int _no;

        public int No { get; }
        public string Name { get; set; }

        private double _price;
        public double Price
        {
            get { return _price; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Pulsuz deyil");

                _price = value;
            }
        }

        public ProductType Type { get; set; }

        public Product(string name, double price, ProductType type)
        {
            _no++;
            No = _no;

            Name = name;
            Price = price;
            Type = type;
        }
    }
}
