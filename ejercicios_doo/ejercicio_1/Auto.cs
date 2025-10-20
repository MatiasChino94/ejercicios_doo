using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicios_doo.ejercicio_1
{
    internal class Auto : Vehiculo
    {
        protected int cantidadPuertas;

        public int CantidadPuertas
        {
            get => cantidadPuertas;
            set => cantidadPuertas = value;
        }

        public Auto() { }

        public Auto(int id, string marca, string modelo, int anio, int cantidadPuertas) : base(id, marca, modelo, anio)
        {
            CantidadPuertas = cantidadPuertas;
        }

        public override void descripcion()
        {
            base.descripcion();
            Console.WriteLine($"Puertas = {CantidadPuertas}");
        }
    }
}
