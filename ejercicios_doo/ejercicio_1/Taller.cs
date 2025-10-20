using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicios_doo.ejercicio_1
{
    internal class Taller
    {
        public List<Vehiculo> vehiculos = new List<Vehiculo>();

        public void Agregar(Vehiculo vehiculo)
        {
            if (vehiculos.Exists(x => x.Id == vehiculo.Id))
            {
                Console.WriteLine($"Ya existe un vehiculo con el Id = {vehiculo.Id}"); 
            }

            vehiculos.Add(vehiculo);
            Console.WriteLine("Vehiculo agregado correctamente");
        }

        public void Modificar(int id, Action<Vehiculo> accion)
        {
            var ve = vehiculos.Find(x => x.Id == id);

            if (ve == null)
            {
                Console.WriteLine($"No se encontro vehiculo con Id = {id}");
                return;
            }

           accion(ve);
           Console.WriteLine("Vehiculo modificado");

        }

        public void Eliminar(int id)
        {
            var veh = vehiculos.Find(x => x.Id == id);

            if (veh == null)
            {
                Console.WriteLine($"No se encontro vehiculo con Id = {id}");
                return;
            }

            vehiculos.Remove(veh);
            Console.WriteLine("Vehiculo Eliminado");
        }

        public void Mostrar()
        {
            foreach(var veh in vehiculos)
            {
                veh.descripcion();
            }
        }
    }
}
