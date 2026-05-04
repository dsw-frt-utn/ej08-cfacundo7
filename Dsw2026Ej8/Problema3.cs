using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Dsw2026Ej8
{
    public class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int valorOriginal = originalValue;
            int valorCopia = valorOriginal;
            valorCopia++;

            Product productoCopiado = product;
            productoCopiado.CambioDescription("Producto modificado");

            return $"{valorOriginal}-{valorCopia}-{product.Description}";
        }
    }
}
