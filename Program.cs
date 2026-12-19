internal class Program
{
    private static void Main(string[] args)
    {
        var productos = new List<(string Nombre, double Precio, int Stock)>
        {
            ("Mouse", 45000, 20),
            ("Teclado", 85000, 8),
            ("Monitor", 650000, 3)
        };
        MostrarProductos(productos);
        AgregarProducto(productos, "Auriculares", 120000, 10);
        MostrarProductos(productos);
        StockMenorDiez(productos);
        StockCritico(productos);
    }
    static void MostrarProductos(List<(string Nombre, double Precio, int Stock)> listaProductos)
    {
        Console.WriteLine("Productos disponibles:");
        foreach (var (Nombre, Precio, Stock) in listaProductos)
        {
            Console.WriteLine($"Nombre: {Nombre,-10}   Precio: {Precio,-10:N2}   Stock: {Stock,-5}");
        }
    }
    static void AgregarProducto(List<(string Nombre, double Precio, int Stock)> listaProductos, string nombre, double precio, int stock)
    {
        listaProductos.Add((nombre, precio, stock));
    }
    static void StockMenorDiez(List<(string Nombre, double Precio, int Stock)> listaProductos)
    {
        Console.WriteLine("Productos con stock menor a 10:");
        foreach (var (Nombre, Precio, Stock) in listaProductos)
        {
            if (Stock < 10)
            {
                Console.WriteLine($"Nombre: {Nombre,-10}   Precio: {Precio,-10:N2}   Stock: {Stock,-5}");
            }
        }
    }
    static void StockCritico(List<(string Nombre, double Precio, int Stock)> listaProductos)
    {
        Console.WriteLine("Productos con stock crítico (0):");
        var ExistenciaCero = listaProductos.Exists(producto => producto.Stock == 0);
       var productosCriticos = listaProductos.FindAll(producto => producto.Stock == 0);
        if (ExistenciaCero)
        {
            foreach (var (Nombre, Precio, Stock) in productosCriticos)
            {
                Console.WriteLine($"Nombre: {Nombre,-10}   Precio: {Precio,-10:N2}   Stock: {Stock,-5}");
            }
        }
        else
        {
            Console.WriteLine("No hay productos con stock crítico.");
        }

    }

}