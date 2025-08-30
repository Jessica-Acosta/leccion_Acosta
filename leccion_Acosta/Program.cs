// See https://aka.ms/new-console-template for more information

using leccion_Acosta.clases;
using leccion_Acosta.CONTEXT;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;


class Program
{
    static void Main(string[] args)
    {

        bool salir = false;
        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("--- Menú de Gestión de Veterinarias ---");
            Console.WriteLine("1. Crear nuevo registro");
            Console.WriteLine("2. Listar todos los registros");
            Console.WriteLine("3. Buscar registro por ID");
            Console.WriteLine("4. Actualizar un registro");
            Console.WriteLine("5. Eliminar un registro");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    CrearRegistro();
                    break;
                case "2":
                    ListarRegistros();
                    break;
                case "3":
                    BuscarRegistro();
                    break;
                case "4":
                    ActualizarRegistro();
                    break;
                case "5":
                    EliminarRegistro();
                    break;
                case "6":
                    salir = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    // Aquí irán los métodos de las operaciones CRUD
    static void CrearRegistro() 
    {
        Console.Clear();
        Console.WriteLine("--- Crear Nuevo Registro de Veterinaria ---");
        Console.Write("Ingrese los datos de la nueva veterinaria:");
        string nombre = Console.ReadLine();
        Console.Write("Ingrese la dirección:");
        string direccion = Console.ReadLine();
        Console.Write("Ingrese el teléfono:");
        string telefono = Console.ReadLine();
        Console.Write("Ingrese la fecha de fundación (yyyy-MM-dd):");
        DateTime fechaFundacion = Convert.ToDateTime(Console.ReadLine());
        Console.Write("Ingrese los ingresos mensuales:");
        decimal ingresosMensuales = Convert.ToDecimal(Console.ReadLine());
        Console.Write("Ingrese el número de empleados:");
        int numeroEmpleados = Convert.ToInt32(Console.ReadLine());
        Console.Write("Ingrese el nombre del propietario:");
        string propietario = Console.ReadLine();

        Veterinaria objVeterinaria = new Veterinaria(nombre, direccion, telefono, Convert.ToDateTime(fechaFundacion),ingresosMensuales,numeroEmpleados,propietario);
            var db = new VeterinariaDbContext();
        db.Veterinarias.Add(objVeterinaria);
        db.SaveChanges();
        Console.WriteLine("Registro creado exitosamente. Presione cualquier tecla para continuar...");
        Console.ReadLine();

    }
    static void ListarRegistros() 
    {
        Console.Clear();
        Console.WriteLine("--- Listado de Veterinarias ---");
        var db = new VeterinariaDbContext();
        var veterinarias = db.Veterinarias.ToList();
        foreach (var vet in veterinarias)
        {
            vet.MostrarInfo();
            Console.WriteLine("-------------------------------");
        }
        Console.ReadLine();

    }
    static void BuscarRegistro()
    {
        Console.Clear();
        Console.WriteLine("--- Buscar Veterinaria por Propietario ---");
        Console.Write("Ingrese el nombre del propietario:");
        string propietario = Console.ReadLine();
        var db = new VeterinariaDbContext();
        var vet = db.Veterinarias.FirstOrDefault(v => v.Propietario == propietario);
        if (vet != null)
        {
            vet.MostrarInfo();
        }
        else
        {
            Console.WriteLine("No se encontró ninguna veterinaria con ese propietario.");
        }
        Console.ReadLine();
    }
    static void ActualizarRegistro() 
    {
        Console.Clear();
        Console.WriteLine("--- Actualizar Registro de Veterinaria ---");
        Console.Write("Ingrese el nombre del propietario de la veterinaria a actualizar:");
        string propietario = Console.ReadLine();
        var db = new VeterinariaDbContext();
        var vet = db.Veterinarias.FirstOrDefault(v => v.Propietario == propietario);
        if (vet != null)
        {
            Console.WriteLine("Ingrese el nuevo nombre (actual: {0}):");
            vet.Nombre = Console.ReadLine();
            Console.WriteLine("Ingrese la nueva dirección (actual: {0}):");
            vet.Direccion = Console.ReadLine();
            Console.WriteLine("Ingrese el nuevo teléfono (actual: {0}):");
            vet.Telefono = Console.ReadLine();
            Console.WriteLine("Ingrese la nueva fecha de fundación (yyyy-MM-dd) (actual: {0}):");
            vet.FechaFundacion = Convert.ToDateTime(Console.ReadLine());
            Console.WriteLine("Ingrese los nuevos ingresos mensuales (actual: {0}):");
            vet.IngresosMensuales = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Ingrese el nuevo número de empleados (actual: {0}):");
            vet.NumeroEmpleados = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingrese el nuevo nombre del propietario (actual: {0}):");
            vet.Propietario = Console.ReadLine();
            db.SaveChanges();
            Console.WriteLine("Registro actualizado exitosamente. Presione cualquier tecla para continuar...");
        }
        else
        {
            Console.WriteLine("No se encontró ninguna veterinaria con ese propietario.");
        }
        Console.ReadLine();
    }
    static void EliminarRegistro() 
    {
        Console.Clear();
        Console.WriteLine("--- Eliminar Registro de Veterinaria ---");
        Console.Write("Ingrese el nombre del propietario de la veterinaria a eliminar:");
        string propietario = Console.ReadLine();
        var db = new VeterinariaDbContext();
        var vet = db.Veterinarias.FirstOrDefault(v => v.Propietario == propietario);
        if (vet != null)
        {
            db.Veterinarias.Remove(vet);
            db.SaveChanges();
            Console.WriteLine("Registro eliminado exitosamente. Presione cualquier tecla para continuar...");
        }
        else
        {
            Console.WriteLine("No se encontró ninguna veterinaria con ese propietario.");
        }
        Console.ReadLine();
    }
}


