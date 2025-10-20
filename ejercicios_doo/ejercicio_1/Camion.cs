using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicios_doo.ejercicio_1
{
    internal class Camion : Vehiculo
    {
        protected double capacidadCarga;

        public double CapacidadCarga
        {
            get => capacidadCarga;
            set => capacidadCarga = value;  
        }

        public Camion() { }

        public Camion(int id, string marca, string modelo, int anio, double capacidadCarga) : base(id, marca, modelo, anio)
        {
            CapacidadCarga = capacidadCarga;
        }

        public override void descripcion()
        {
            base.descripcion();
            Console.WriteLine($"Capacidad de Carga = {CapacidadCarga}");
        }   
    }
}
