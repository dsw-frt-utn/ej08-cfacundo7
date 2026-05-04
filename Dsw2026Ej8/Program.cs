using Dsw2026Ej8;

Console.WriteLine("PROBLEMA 1 - ProductHelper");

ProductHelper helper = new ProductHelper();

string etiquetaProducto = helper.ObtenerEtiquetaProducto(1001, "Mouse Gamer", 25000m);

Console.WriteLine(etiquetaProducto);

Console.WriteLine();

Console.WriteLine("PROBLEMA 2 - Resumen de venta");

Problema2 problema2 = new Problema2();

string resumenVenta1 = problema2.CrearResumenVenta(10, "Teclado Mecánico", 3, 1500m);

string resumenVenta2 = problema2.CrearResumenVenta(11, "Auriculares", 0, 8000m);

Console.WriteLine(resumenVenta1);
Console.WriteLine(resumenVenta2);

Console.WriteLine();

Console.WriteLine("PROBLEMA 3 - Copias por valor y referencia");

Product product = new Product("Producto original");

Problema3 problema3 = new Problema3();

string resultadoCopias = problema3.CompararCopias(5, product);

Console.WriteLine(resultadoCopias);

Console.WriteLine();

Console.WriteLine("PROBLEMA 4 - Promedio de notas");

Problema4 problema4 = new Problema4();

double promedio1 = problema4.CalcularPromedio(8, 10, null);
double promedio2 = problema4.CalcularPromedio(8, -1, 12);
double promedio3 = problema4.CalcularPromedio(null, null, null);

Console.WriteLine($"Promedio 1: {promedio1}");
Console.WriteLine($"Promedio 2: {promedio2}");
Console.WriteLine($"Promedio 3: {promedio3}");

Console.WriteLine();

Console.WriteLine("PROBLEMA 5 - Polimorfismo en ventas");

Problema5 problema5 = new Problema5();

Sale ventaMinorista = new RetailSale(1000m);
Sale ventaMayorista = new WholesaleSale(1000m);

decimal totalMinorista = problema5.ObtenerImporteFinal(ventaMinorista);
decimal totalMayorista = problema5.ObtenerImporteFinal(ventaMayorista);

Console.WriteLine($"Venta minorista: {totalMinorista}");
Console.WriteLine($"Venta mayorista: {totalMayorista}");

Console.WriteLine();

Console.WriteLine("PROBLEMA 6 - Normalizar código de producto");

Problema6 problema6 = new Problema6();

string codigoNormalizado1 = problema6.NormalizarCodigoProducto(" ab 123 x ");
string codigoNormalizado2 = problema6.NormalizarCodigoProducto(" producto    especial 2026 ");
string codigoNormalizado3 = problema6.NormalizarCodigoProducto(null!);

Console.WriteLine(codigoNormalizado1);
Console.WriteLine(codigoNormalizado2);
Console.WriteLine(codigoNormalizado3);

Console.WriteLine();

Console.WriteLine("Fin de pruebas.");