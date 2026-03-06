using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial1Programacion1G2
{
    // --- Clases Hijas para soportar la lógica del Main ---

    public class Carro : Vehiculo
    {
        public int Puertas { get; set; }
        public Carro(string marca, string modelo, int anio, int puertas) : base(marca, modelo, anio)
        {
            Puertas = puertas;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine("Puertas: " + Puertas);
        }

        public override void Encender()
        {
            Console.WriteLine("El carro enciende el motor de combustión...");
        }
    }

    public class Moto : Vehiculo
    {
        public bool TieneCasco { get; set; }
        public Moto(string marca, string modelo, int anio, bool tieneCasco) : base(marca, modelo, anio)
        {
            TieneCasco = tieneCasco;
        }

        public override void Encender()
        {
            Console.WriteLine("La moto enciende con el arranque eléctrico...");
        }
    }

    // --- Clase Base Original ---

    public class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }

        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine("Vehículo:");
            Console.WriteLine("Marca: " + Marca);
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Año: " + Anio);
        }

        public virtual void Encender()
        {
            Console.WriteLine("El vehículo se está encendiendo...");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   SISTEMA DE VEHICULOS - PARCIAL   ");
            Console.WriteLine("====================================");
            Console.WriteLine();

            // TODO: Crear una lista de tipo Vehiculo
            // Ejemplo: List<Vehiculo> vehiculos = new List<Vehiculo>();
            List<Vehiculo> listaVehiculos = new List<Vehiculo>();

            // TODO: Crear al menos DOS objetos de clases hijas
            // Ejemplo: Carro, Moto
            Carro miCarro = new Carro("Toyota", "Hilux", 2021, 4);
            Moto miMoto = new Moto("Honda", "CB500", 2023, true);

            // TODO: Agregar los objetos a la lista
            listaVehiculos.Add(miCarro);
            listaVehiculos.Add(miMoto);

            // TODO: Recorrer la lista usando foreach
            foreach (Vehiculo vehiculo in listaVehiculos)
            {
                // TODO: Llamar a los métodos
                // MostrarInformacion()
                // Encender()
                vehiculo.MostrarInformacion();
                vehiculo.Encender();
                Console.WriteLine("------------------------------------");
            }

            Console.WriteLine();
            Console.WriteLine("Programa finalizado.");
            Console.ReadKey();
        }
    }
}
