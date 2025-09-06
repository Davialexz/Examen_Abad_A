using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NegocioApp
{
    public class Negocio
    {
        // Atributos (más de 10)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [Required]
        [MaxLength(200)]
        public string Direccion { get; set; }

        [Required]
        [MaxLength(50)]
        public string TipoNegocio { get; set; }

        [Required]
        public decimal IngresosMensuales { get; set; } // decimal

        [Required]
        public int Empleados { get; set; } // integer

        [Required]
        public DateTime FechaFundacion { get; set; } // date

        [Required]
        public bool Activo { get; set; }

        [MaxLength(15)]
        public string Telefono { get; set; }

        [MaxLength(100)]
        public string Email { get; set; }

        // Campos calculados (no se pasan como parámetros)
        public int AniosOperando { get; set; }
        public decimal IngresosAnuales { get; set; }
        public string Estado { get; set; }

        // Constructor con máximo 7 parámetros
        public Negocio(string nombre, string direccion, string tipoNegocio,
                      decimal ingresosMensuales, int empleados, DateTime fechaFundacion,
                      string telefono)
        {
            Nombre = nombre;
            Direccion = direccion;
            TipoNegocio = tipoNegocio;
            IngresosMensuales = ingresosMensuales;
            Empleados = empleados;
            FechaFundacion = fechaFundacion;
            Telefono = telefono;

            // Campos calculados automáticamente
            CalcularAniosOperando();
            CalcularIngresosAnuales();
            DeterminarEstado();
            Activo = true;
            Email = $"{nombre.ToLower().Replace(" ", "")}@negocio.com";
        }

        // Constructor vacío para EF
        public Negocio() { }

        // Métodos para calcular campos (CAMBIADOS A PUBLIC)
        public void CalcularAniosOperando()
        {
            AniosOperando = DateTime.Now.Year - FechaFundacion.Year;
        }

        public void CalcularIngresosAnuales()
        {
            IngresosAnuales = IngresosMensuales * 12;
        }

        public void DeterminarEstado()
        {
            if (IngresosMensuales > 10000 && Empleados > 5)
                Estado = "Próspero";
            else if (IngresosMensuales > 5000)
                Estado = "Estable";
            else
                Estado = "Emergente";
        }

        // Getters y Setters (propiedades de C#)
        public string GetNombre() => Nombre;
        public void SetNombre(string value) => Nombre = value;

        public string GetDireccion() => Direccion;
        public void SetDireccion(string value) => Direccion = value;

        public decimal GetIngresosMensuales() => IngresosMensuales;
        public void SetIngresosMensuales(decimal value)
        {
            IngresosMensuales = value;
            CalcularIngresosAnuales();
            DeterminarEstado();
        }

        public int GetEmpleados() => Empleados;
        public void SetEmpleados(int value)
        {
            Empleados = value;
            DeterminarEstado();
        }

        public DateTime GetFechaFundacion() => FechaFundacion;
        public void SetFechaFundacion(DateTime value)
        {
            FechaFundacion = value;
            CalcularAniosOperando();
        }

        public string GetTelefono() => Telefono;
        public void SetTelefono(string value) => Telefono = value;

        public bool GetActivo() => Activo;
        public void SetActivo(bool value) => Activo = value;

        public string GetEmail() => Email;
        public void SetEmail(string value) => Email = value;

        public int GetAniosOperando() => AniosOperando;
        public decimal GetIngresosAnuales() => IngresosAnuales;
        public string GetEstado() => Estado;
    }
}
