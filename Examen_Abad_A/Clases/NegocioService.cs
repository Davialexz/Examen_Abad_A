using System;
using System.Collections.Generic;
using System.Linq;

namespace NegocioApp
{
    public class NegocioService
    {
        private readonly NegocioContext _context;

        public NegocioService()
        {
            _context = new NegocioContext();
        }

        // CREATE
        public void CrearNegocio(Negocio negocio)
        {
            try
            {
                _context.Negocios.Add(negocio);
                _context.SaveChanges();
                Console.WriteLine("✓ Negocio creado exitosamente!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error al crear negocio: {ex.Message}");
            }
        }

        // READ - Todos
        public List<Negocio> ConsultarTodos()
        {
            try
            {
                return _context.Negocios.OrderBy(n => n.Id).ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error al consultar negocios: {ex.Message}");
                return new List<Negocio>();
            }
        }

        // READ - Por ID
        public Negocio ConsultarPorId(int id)
        {
            try
            {
                return _context.Negocios.Find(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error al buscar negocio: {ex.Message}");
                return null;
            }
        }

        // UPDATE
        public bool ModificarNegocio(Negocio negocio)
        {
            try
            {
                var negocioExistente = _context.Negocios.Find(negocio.Id);
                if (negocioExistente != null)
                {
                    // Actualizar propiedades básicas
                    negocioExistente.Nombre = negocio.Nombre;
                    negocioExistente.Direccion = negocio.Direccion;
                    negocioExistente.TipoNegocio = negocio.TipoNegocio;
                    negocioExistente.IngresosMensuales = negocio.IngresosMensuales;
                    negocioExistente.Empleados = negocio.Empleados;
                    negocioExistente.FechaFundacion = negocio.FechaFundacion;
                    negocioExistente.Telefono = negocio.Telefono;
                    negocioExistente.Activo = negocio.Activo;
                    negocioExistente.Email = negocio.Email;

                    // Recalcular campos (ahora son públicos)
                    negocioExistente.CalcularAniosOperando();
                    negocioExistente.CalcularIngresosAnuales();
                    negocioExistente.DeterminarEstado();

                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error al modificar negocio: {ex.Message}");
                return false;
            }
        }

        // DELETE
        public bool EliminarNegocio(int id)
        {
            try
            {
                var negocio = _context.Negocios.Find(id);
                if (negocio != null)
                {
                    _context.Negocios.Remove(negocio);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error al eliminar negocio: {ex.Message}");
                return false;
            }
        }
    }
}
