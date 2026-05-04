using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    public class Product
    {
        public string Description { get; set; }

        public Product()
        {
            Description = string.Empty;
        }

        public Product(string description)
        {
            Description = description;
        }

        public void CambioDescription(string newDescription)
        {

            Description = newDescription;
        }
    }
}