using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller.NET
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// Ejercicio 1: Sistema de Gestión de Personas
            //Console.WriteLine("Ejercicio 1: Persona");
            //Persona persona = new Persona();
            //persona.Nombre = "Carlos Pérez";
            //persona.Edad = 25;
            //persona.Documento = "123456789";
            //persona.MostrarDatos();
            //Console.WriteLine($"¿Es mayor de edad? {persona.EsMayorDeEdad()}");
            //Console.WriteLine();
            ////--------------------------------//


            //// Ejercicio 2: Cuenta Bancaria
            //Console.WriteLine("Ejercicio 2: Cuenta Bancaria");
            //CuentaBancaria cuenta = new CuentaBancaria();
            //cuenta.Titular = "Ana Gómez";
            //cuenta.NumeroCuenta = "00012345";
            //cuenta.Depositar(500);
            //cuenta.Retirar(200);
            //cuenta.MostrarSaldo();
            //Console.WriteLine();
            ////--------------------------------//


            //// Ejercicio 3: Sistema de Vehículos
            //Console.WriteLine("Ejercicio 3: Vehículos");
            //List<Vehiculo> vehiculos = new List<Vehiculo>
            //{
            //    new Automovil { Marca = "Toyota", Modelo = "Corolla", Año = 2022, Precio = 20000, CantidadPuertas = 4 },
            //    new Motocicleta { Marca = "Yamaha", Modelo = "R3", Año = 2021, Precio = 6000, Cilindraje = 321 }
            //};
            //foreach (var v in vehiculos)
            //{
            //    v.MostrarInfo();
            //}
            //Console.WriteLine();
            ////--------------------------------//

            //// Ejercicio 4: Tienda en Línea
            //Console.WriteLine("Ejercicio 4: Tienda en Línea");
            //Producto laptop = new Electronico { Nombre = "Laptop", Precio = 1500, Stock = 10, GarantiaMeses = 12 };
            //Producto camiseta = new Ropa { Nombre = "Camiseta", Precio = 50, Stock = 30, Talla = "M" };
            //laptop.AplicarDescuento();
            //camiseta.AplicarDescuento();
            //laptop.MostrarProducto();
            //camiseta.MostrarProducto();
            //Console.WriteLine();
            ////--------------------------------//

            //// Ejercicio 5: Gestión de Empleados
            //Console.WriteLine("Ejercicio 5: Empleados");
            //Empleado e1 = new EmpleadoTiempoCompleto { Nombre = "Luis", SalarioBase = 3000 };
            //Empleado e2 = new EmpleadoPorHoras { Nombre = "Marta", SalarioBase = 20, HorasTrabajadas = 120 };
            //Console.WriteLine($"{e1.Nombre} - Salario: ${e1.CalcularSalario()}");
            //Console.WriteLine($"{e2.Nombre} - Salario: ${e2.CalcularSalario()}");
            //Console.WriteLine();
            ////--------------------------------//

            //// Ejercicio 6: Sistema de Facturación
            //Console.WriteLine("Ejercicio 6: Facturación");
            //List<Factura> facturas = new List<Factura>
            //{
            //    new FacturaElectronica { NumeroFactura = "FE001", Cliente = "Juan", Total = 100 },
            //    new FacturaFisica { NumeroFactura = "FF002", Cliente = "Laura", Total = 250 }
            //};
            //foreach (var f in facturas)
            //{
            //    f.GenerarFactura();
            //}
            //Console.WriteLine();
            ////--------------------------------//


            //// Ejercicio 7: Sistema de Publicaciones
            //Console.WriteLine("Ejercicio 7: Publicaciones");
            //List<Publicacion> publicaciones = new List<Publicacion>
            //{
            //    new PublicacionTexto { Autor = "Pedro", Contenido = "¡Hola mundo!", FechaPublicacion = DateTime.Now },
            //    new PublicacionImagen { Autor = "Lucía", Contenido = "Foto en la playa", FechaPublicacion = DateTime.Now, UrlImagen = "http://imagen.com/playa.jpg" },
            //    new PublicacionVideo { Autor = "Sofía", Contenido = "Video de viaje", FechaPublicacion = DateTime.Now, UrlVideo = "http://video.com/viaje.mp4", Duracion = 120 }
            //};
            //foreach (var pub in publicaciones)
            //{
            //    pub.MostrarPublicacion();
            //}
            //Console.WriteLine();
            ////--------------------------------//

            //// Ejercicio 8: Sistema de Reservas de Hotel
            //Console.WriteLine("Ejercicio 8: Reservas de Hotel");
            //List<IReservable> reservables = new List<IReservable>
            //{
            //    new HabitacionHotel { Numero = 101 },
            //    new SalonEventos { NombreSalon = "Gran Salón" }
            //};
            //foreach (var r in reservables)
            //{
            //    r.Reservar();
            //    r.CancelarReserva();
            //}
        }      
    }

    internal class Automovil : Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Año { get; set; }
        public int Precio { get; set; }
        public int CantidadPuertas { get; set; }
    }
}

