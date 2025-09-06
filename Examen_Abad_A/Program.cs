using System;
using System.Linq;

namespace NegocioApp
{
    class Program
    {
        private static NegocioService _negocioService = new NegocioService();

        static void Main(string[] args)
        {
            Console.Title = "Sistema de Gestión - Negocios";
            MostrarMenuPrincipal();
        }

        static void MostrarMenuPrincipal()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("      SISTEMA DE NEGOCIOS          ");
                Console.WriteLine("====================================");
                Console.WriteLine("a. Crear Negocio");
                Console.WriteLine("b. Consultar todos los Negocios");
                Console.WriteLine("c. Consultar Negocio por Id");
                Console.WriteLine("d. Modificar Negocio");
                Console.WriteLine("e. Eliminar Negocio");
                Console.WriteLine("f. Salir");
                Console.WriteLine("====================================");
                Console.Write("Seleccione una opción: ");

                var opcion = Console.ReadLine()?.ToLower();

                switch (opcion)
                {
                    case "a":
                        CrearNegocio();
                        break;
                    case "b":
                        ConsultarTodosNegocios();
                        break;
                    case "c":
                        ConsultarNegocioPorId();
                        break;
                    case "d":
                        ModificarNegocio();
                        break;
                    case "e":
                        EliminarNegocio();
                        break;
                    case "f":
                        Console.WriteLine("¡Gracias por usar el sistema!");
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CrearNegocio()
        {
            Console.Clear();
            Console.WriteLine("CREAR NUEVO NEGOCIO");
            Console.WriteLine("===================");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Dirección: ");
            string direccion = Console.ReadLine();

            Console.Write("Tipo de Negocio: ");
            string tipoNegocio = Console.ReadLine();

            Console.Write("Ingresos Mensuales: ");
            decimal ingresosMensuales = decimal.Parse(Console.ReadLine());

            Console.Write("Número de Empleados: ");
            int empleados = int.Parse(Console.ReadLine());

            Console.Write("Fecha de Fundación (yyyy-mm-dd): ");
            DateTime fechaFundacion = DateTime.Parse(Console.ReadLine());

            Console.Write("Teléfono: ");
            string telefono = Console.ReadLine();

            var negocio = new Negocio(nombre, direccion, tipoNegocio, ingresosMensuales,
                                    empleados, fechaFundacion, telefono);

            _negocioService.CrearNegocio(negocio);
            PresionarParaContinuar();
        }

        static void ConsultarTodosNegocios()
        {
            Console.Clear();
            Console.WriteLine("LISTA DE NEGOCIOS");
            Console.WriteLine("=================");

            var negocios = _negocioService.ConsultarTodos();

            if (negocios.Any())
            {
                foreach (var negocio in negocios)
                {
                    Console.WriteLine($"ID: {negocio.Id} | {negocio.Nombre} | {negocio.TipoNegocio}");
                    Console.WriteLine($"Ingresos: {negocio.IngresosMensuales:C} | Empleados: {negocio.Empleados} | Estado: {negocio.Estado}");
                    Console.WriteLine("------------------------------------------------------------------------");
                }
                Console.WriteLine($"\nTotal de negocios: {negocios.Count}");
            }
            else
            {
                Console.WriteLine("No hay negocios registrados.");
            }

            PresionarParaContinuar();
        }

        static void ConsultarNegocioPorId()
        {
            Console.Clear();
            Console.WriteLine("CONSULTAR NEGOCIO POR ID");
            Console.WriteLine("========================");

            Console.Write("Ingrese el ID del negocio: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var negocio = _negocioService.ConsultarPorId(id);
                if (negocio != null)
                {
                    MostrarNegocio(negocio);
                }
                else
                {
                    Console.WriteLine("✗ No se encontró ningún negocio con ese ID.");
                }
            }
            else
            {
                Console.WriteLine("✗ ID no válido.");
            }

            PresionarParaContinuar();
        }

        static void ModificarNegocio()
        {
            Console.Clear();
            Console.WriteLine("MODIFICAR NEGOCIO");
            Console.WriteLine("=================");

            Console.Write("Ingrese el ID del negocio a modificar: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var negocio = _negocioService.ConsultarPorId(id);
                if (negocio != null)
                {
                    MostrarNegocio(negocio);
                    Console.WriteLine("\nIngrese los nuevos datos:");

                    Console.Write($"Nombre ({negocio.Nombre}): ");
                    var nombre = Console.ReadLine();
                    if (!string.IsNullOrEmpty(nombre)) negocio.SetNombre(nombre);

                    Console.Write($"Dirección ({negocio.Direccion}): ");
                    var direccion = Console.ReadLine();
                    if (!string.IsNullOrEmpty(direccion)) negocio.SetDireccion(direccion);

                    Console.Write($"Tipo de Negocio ({negocio.TipoNegocio}): ");
                    var tipoNegocio = Console.ReadLine();
                    if (!string.IsNullOrEmpty(tipoNegocio)) negocio.TipoNegocio = tipoNegocio;

                    Console.Write($"Ingresos Mensuales ({negocio.IngresosMensuales}): ");
                    var ingresosStr = Console.ReadLine();
                    if (decimal.TryParse(ingresosStr, out decimal ingresos)) negocio.SetIngresosMensuales(ingresos);

                    Console.Write($"Empleados ({negocio.Empleados}): ");
                    var empleadosStr = Console.ReadLine();
                    if (int.TryParse(empleadosStr, out int empleados)) negocio.SetEmpleados(empleados);

                    Console.Write($"Teléfono ({negocio.Telefono}): ");
                    var telefono = Console.ReadLine();
                    if (!string.IsNullOrEmpty(telefono)) negocio.Telefono = telefono;

                    if (_negocioService.ModificarNegocio(negocio))
                    {
                        Console.WriteLine("✓ Negocio modificado exitosamente!");
                    }
                    else
                    {
                        Console.WriteLine("✗ Error al modificar el negocio.");
                    }
                }
                else
                {
                    Console.WriteLine("✗ No se encontró ningún negocio con ese ID.");
                }
            }
            else
            {
                Console.WriteLine("✗ ID no válido.");
            }

            PresionarParaContinuar();
        }

        static void EliminarNegocio()
        {
            Console.Clear();
            Console.WriteLine("ELIMINAR NEGOCIO");
            Console.WriteLine("================");

            Console.Write("Ingrese el ID del negocio a eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var negocio = _negocioService.ConsultarPorId(id);
                if (negocio != null)
                {
                    MostrarNegocio(negocio);
                    Console.Write("\n¿Está seguro de que desea eliminar este negocio? (s/n): ");
                    var confirmacion = Console.ReadLine();

                    if (confirmacion?.ToLower() == "s")
                    {
                        if (_negocioService.EliminarNegocio(id))
                        {
                            Console.WriteLine("✓ Negocio eliminado exitosamente!");
                        }
                        else
                        {
                            Console.WriteLine("✗ Error al eliminar el negocio.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Operación cancelada.");
                    }
                }
                else
                {
                    Console.WriteLine("✗ No se encontró ningún negocio con ese ID.");
                }
            }
            else
            {
                Console.WriteLine("✗ ID no válido.");
            }

            PresionarParaContinuar();
        }

        static void MostrarNegocio(Negocio negocio)
        {
            Console.WriteLine("\nDETALLES DEL NEGOCIO");
            Console.WriteLine("=====================");
            Console.WriteLine($"ID: {negocio.Id}");
            Console.WriteLine($"Nombre: {negocio.Nombre}");
            Console.WriteLine($"Dirección: {negocio.Direccion}");
            Console.WriteLine($"Tipo: {negocio.TipoNegocio}");
            Console.WriteLine($"Ingresos Mensuales: {negocio.IngresosMensuales:C}");
            Console.WriteLine($"Ingresos Anuales: {negocio.IngresosAnuales:C}");
            Console.WriteLine($"Empleados: {negocio.Empleados}");
            Console.WriteLine($"Fecha Fundación: {negocio.FechaFundacion:yyyy-MM-dd}");
            Console.WriteLine($"Años Operando: {negocio.AniosOperando}");
            Console.WriteLine($"Teléfono: {negocio.Telefono}");
            Console.WriteLine($"Email: {negocio.Email}");
            Console.WriteLine($"Estado: {negocio.Estado}");
            Console.WriteLine($"Activo: {negocio.Activo}");
        }

        static void PresionarParaContinuar()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}
