using System;

namespace Empresa_Bus
{
    public class Pasajero
    {
        public string Dni { get; set; }

        public string Nombre { get; set; }

        public string Destino { get; set; }

        public Pasajero(string dni, string nombre, string destino)
        {
            Dni = dni;
            Nombre = nombre;
            Destino = destino;
        }

        public override string ToString()
        {
            return $"{Dni} - {Nombre} - {Destino}";
        }
    }
}
