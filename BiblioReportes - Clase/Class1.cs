using System;
using BiblioRegistro;
using BiblioVentas_Clases;

namespace BiblioReportes
{
    public class RReportes
    {
        public static int MenuReportes()
        {
            int opcion = 0;
            ConsoleKey tecla;

            string[] menu = {
                "REPORTE DE PRODUCTOS",
                "REPORTE DE CLIENTES",
                "REPORTE DE VENDEDORES",
                "REPORTE DE PROVEEDORES",
                "REPORTE DE BOLETAS",
                "VOLVER"
            };

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== MENU DE REPORTES =====\n");

                for (int i = 0; i < menu.Length; i++)
                {
                    if (i == opcion)
                        Console.WriteLine(">> " + menu[i]);
                    else
                        Console.WriteLine("   " + menu[i]);
                }

                tecla = Console.ReadKey(true).Key;

                if (tecla == ConsoleKey.UpArrow)
                {
                    opcion--;
                    if (opcion < 0) opcion = menu.Length - 1;
                }

                if (tecla == ConsoleKey.DownArrow)
                {
                    opcion++;
                    if (opcion >= menu.Length) opcion = 0;
                }

                if (tecla == ConsoleKey.Enter)
                    return opcion;
            }
        }

        // =============================
        // PRODUCTOS
        // =============================
        public static void ReporteProductos()
        {
            Console.Clear();
            Console.WriteLine("==== REPORTE DE PRODUCTOS ====\n");

            if (RProducto.listaProductos.Count == 0)
            {
                Console.WriteLine("No hay productos registrados.");
            }
            else
            {
                Console.WriteLine("CODIGO     NOMBRE          PRECIO     STOCK");
                Console.WriteLine("------------------------------------------------");

                foreach (var p in RProducto.listaProductos)
                {
                    Console.WriteLine(p.Codigo + "     " +
                                      p.Nombre + "     " +
                                      p.Precio + "     " +
                                      p.Stock);
                }
            }

            Console.WriteLine("\nPresione una tecla...");
            Console.ReadKey();
        }

        // =============================
        // CLIENTES
        // =============================
        public static void ReporteClientes()
        {
            Console.Clear();
            Console.WriteLine("==== REPORTE DE CLIENTES ====\n");

            if (RCliente.listaClientes.Count == 0)
            {
                Console.WriteLine("No hay clientes registrados.");
            }
            else
            {
                Console.WriteLine("DNI       NOMBRE      APELLIDO      TELEFONO");
                Console.WriteLine("------------------------------------------------");

                foreach (var c in RCliente.listaClientes)
                {
                    Console.WriteLine(c.DNI + "     " +
                                      c.Nombre + "     " +
                                      c.Apellido + "     " +
                                      c.Telefono);
                }
            }

            Console.WriteLine("\nPresione una tecla...");
            Console.ReadKey();
        }

        // =============================
        // VENDEDORES
        // =============================
        public static void ReporteVendedores()
        {
            Console.Clear();
            Console.WriteLine("==== REPORTE DE VENDEDORES ====\n");

            if (RVendedor.listaVendedores.Count == 0)
            {
                Console.WriteLine("No hay vendedores registrados.");
            }
            else
            {
                Console.WriteLine("DNI       NOMBRE        APELLIDO       SUELDO       TELEFONO");
                Console.WriteLine("--------------------------------------------------------------");

                foreach (var v in RVendedor.listaVendedores)
                {
                    Console.WriteLine(v.Codigo + "     " +
                                      v.Nombre + "     " +
                                      v.Apellidos + "     " +
                                      v.Sueldo + "     " +
                                      v.Telefono);
                }
            }

            Console.WriteLine("\nPresione una tecla...");
            Console.ReadKey();
        }

        // =============================
        // PROVEEDORES
        // =============================
        public static void ReporteProveedores()
        {
            Console.Clear();
            Console.WriteLine("==== REPORTE DE PROVEEDORES ====\n");

            if (RProveedores.listaProveedores.Count == 0)
            {
                Console.WriteLine("No hay proveedores registrados.");
            }
            else
            {
                Console.WriteLine("CODIGO    EMPRESA       RUC         TELEFONO");
                Console.WriteLine("------------------------------------------------");

                foreach (var p in RProveedores.listaProveedores)
                {
                    Console.WriteLine(p.Codigo + "     " +
                                      p.Empresa + "     " +
                                      p.RUC + "     " +
                                      p.Telefono);
                }
            }

            Console.WriteLine("\nPresione una tecla...");
            Console.ReadKey();
        }

        // =============================
        // BOLETAS
        // =============================
        public static void ReporteBoletas()
        {
            Console.Clear();
            Console.WriteLine("==== REPORTE DE BOLETAS ====\n");

            if (VBoleta.listaBoleta.Count == 0)
            {
                Console.WriteLine("No hay boletas registradas.");
            }
            else
            {
                Console.WriteLine("NRO     DNI CLIENTE      CLIENTE       VENDEDOR       TOTAL");
                Console.WriteLine("----------------------------------------------------------------");

                foreach (var b in VBoleta.listaBoleta)
                {
                    Console.WriteLine(b.NROBOLETA + "     " +
                                      b.DNICLIENTE + "         " +
                                      b.CLIENTE + "         " +
                                      b.VENDEDOR + "        " +
                                      b.TOTAL);
                }
            }

            Console.WriteLine("\nPresione una tecla...");
            Console.ReadKey();
        }
    }
}
