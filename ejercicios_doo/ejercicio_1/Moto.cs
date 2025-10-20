using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicios_doo.ejercicio_1
{
    internal class Moto : Vehiculo
    {
        protected double cilindrada;

        public double Cilindrada
        {
            get => cilindrada;
            set => cilindrada = value;
        }

        public Moto()
        {

        }

        public Moto(int id, string marca, string modelo, int anio, double cilindrada) : base(id, marca, modelo, anio)
        {
            Cilindrada = cilindrada;
        }

        public override void descripcion()
        {
            base.descripcion();
            Console.WriteLine($"Cilindrada = {Cilindrada}");
        }
    }
}
