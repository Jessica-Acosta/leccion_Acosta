using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace leccion_Acosta.clases
{
    [Table("Veterinaria")]
    public class Veterinaria
    {
        public Veterinaria(string nombre, string direccion, string telefono, DateTime fechaFundacion, decimal ingresosMensuales, int numeroEmpleados, string propietario)
        {
            this.Nombre = nombre;
            this.Direccion = direccion;
            this.Telefono = telefono;
            this.FechaFundacion = fechaFundacion;
            this.IngresosMensuales = ingresosMensuales;
            this.NumeroEmpleados = numeroEmpleados;
            this.Propietario = propietario;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("Id")]
        public int Id { get; set; } // int
        [Required]
        [Column("Nombre")]
        [MaxLength (100)]
        public string Nombre { get; set; } // varchar
        
        [Required]
        [Column("Direccion")]
        [MaxLength(200)]
        public string Direccion { get; set; } // varchar

        [Required]
        [Column("Telefono")]
        [MaxLength(15)]
        public string Telefono { get; set; } // varchar

        [Required]
        [Column("FechaFundacion")]
        public DateTime FechaFundacion { get; set; } // date

        [Required]
        [Column("IngresosMensuales")]
        [DataType ("decimal(10,2)")]

        public decimal IngresosMensuales { get; set; } // decimal

        [Required]
        [Column("NumeroEmpleados")]
        [MaxLength(100)]
        public int NumeroEmpleados { get; set; } // int

   

        [Required]
        [Column("Propietario")]
        [MaxLength(100)]
        public string Propietario { get; set; } // varchar

        public void MostrarInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Dirección: {Direccion}");
            Console.WriteLine($"Teléfono: {Telefono}");
            Console.WriteLine($"Fecha de Fundación: {FechaFundacion.ToShortDateString()}");
            Console.WriteLine($"Ingresos Mensuales: {IngresosMensuales:C}");
            Console.WriteLine($"Número de Empleados: {NumeroEmpleados}");

            Console.WriteLine($"Propietario: {Propietario}");
        }
    }
}

