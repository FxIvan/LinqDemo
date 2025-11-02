using System;
using System.Collections.Generic;
using System.Linq;

namespace EjemplosLINQ
{
    // Clase usada en algunos ejemplos
    public class Cliente
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
    }

    public class Producto
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EJEMPLOS LINQ EN C# ===\n");

            // =====================================================
            // 1️ Filtrar números pares
            // =====================================================
            /*
             * La cláusula from especifica la fuente de datos, la cláusula where aplica el filtro
             * y la cláusula select especifica el tipo de los elementos devueltos.
             */
            int[] numeros = { 1, 2, 3, 4, 5, 6, 7 };

            var pares = from n in numeros
                        where n % 2 == 0
                        select n;

            Console.WriteLine("1️ Números pares:");
            foreach (var n in pares)
                Console.WriteLine(n);

            // =====================================================
            // 2️ Contar resultados con Count()
            // =====================================================
            /*
                Count() → devuelve la cantidad de elementos.
             */
            int cantidadPares = (from n in numeros
                                 where n % 2 == 0
                                 select n).Count();

            Console.WriteLine($"\n2️⃣ Cantidad de números pares: {cantidadPares}");

            // =====================================================
            // 3️ Transformar resultados con Select()
            // =====================================================
            /*
                Select() → transforma los elementos en una nueva forma.
             */
            string[] nombres = { "Ana", "Carlos", "Pedro" };

            var nombresMayuscula = from n in nombres
                                   select n.ToUpper();

            Console.WriteLine("\n3️ Nombres en mayúsculas:");
            foreach (var nombre in nombresMayuscula)
                Console.WriteLine(nombre);

            // =====================================================
            // 4️ Ordenar resultados con orderby
            // =====================================================
            /*
                OrderBy() / OrderByDescending() → ordena los resultados.
             */
            string[] nombresDesordenados = { "Lucía", "Ana", "Carlos" };

            var ordenados = from n in nombresDesordenados
                            orderby n
                            select n;

            Console.WriteLine("\n4️ Nombres ordenados alfabéticamente:");
            foreach (var nombre in ordenados)
                Console.WriteLine(nombre);

            // =====================================================
            // 5️ LINQ con objetos (List<Cliente>)
            // =====================================================
            List<Cliente> clientes = new List<Cliente>
            {
                new Cliente { Nombre = "Ana", Edad = 25 },
                new Cliente { Nombre = "Carlos", Edad = 40 },
                new Cliente { Nombre = "Lucía", Edad = 30 }
            };

            var mayoresDe30 = from c in clientes
                              where c.Edad > 30
                              orderby c.Nombre
                              select c;

            Console.WriteLine("\n5️⃣ Clientes mayores de 30 años:");
            foreach (var cliente in mayoresDe30)
                Console.WriteLine($"{cliente.Nombre} - {cliente.Edad} años");

            // =====================================================
            // 6️ Unión de datos con Concat()
            // =====================================================
            /*
                Se puede usar la cláusula join o el método de extensión Concat() dependiendo de si se necesita una unión relacional o una concatenación de secuencias.
             */
            string[] clientesNombres = { "Ana", "Carlos" };
            string[] proveedores = { "Laura", "Mario" };

            var todos = clientesNombres.Concat(proveedores);

            Console.WriteLine("\n6️⃣ Clientes y proveedores (unidos con Concat):");
            foreach (var persona in todos)
                Console.WriteLine(persona);

            // =====================================================
            // 7️ Creación de nuevos tipos con select (tipo anónimo)
            // =====================================================
            List<Producto> productos = new List<Producto>
            {
                new Producto { Nombre = "Café", Precio = 1200 },
                new Producto { Nombre = "Azúcar", Precio = 800 },
                new Producto { Nombre = "Yerba", Precio = 1500 }
            };

            var resumen = from p in productos
                          select new
                          {
                              p.Nombre,
                              PrecioFinal = p.Precio * 1.21  // +21% IVA
                          };

            Console.WriteLine("\n7️⃣ Resumen de productos con IVA:");
            foreach (var item in resumen)
                Console.WriteLine($"{item.Nombre}: ${item.PrecioFinal}");

            // =====================================================
            // FIN
            // =====================================================
            Console.WriteLine("\n=== Fin de los ejemplos LINQ ===");
        }
    }
}
