using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsCuentaBancaria
{
    public class Cliente : Persona
    {
        private string _direccion;

        public string Direccion
        {
            get { return _direccion; }
            set { _direccion = value; }
        }

        public Cliente(int id, string nombre, string telefono, string direccion)
            : base(id, nombre, telefono)
        {
            _direccion = direccion;
        }

        public override string MostrarInformacion()
        {
            return $"Cliente: {Nombre} | Tel: {Telefono} | Dirección: {_direccion}";
        }
    }

}
