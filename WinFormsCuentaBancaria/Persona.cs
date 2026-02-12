using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsCuentaBancaria


{ 
        public abstract class Persona
        {
            private int _id;
            private string _nombre;
            private string _telefono;

            public int Id
            {
                get { return _id; }
            }

            public string Nombre
            {
                get { return _nombre; }
                set { _nombre = value; }
            }

            public string Telefono
            {
                get { return _telefono; }
                set { _telefono = value; }
            }

            protected Persona(int id, string nombre, string telefono)
            {
                _id = id;
                _nombre = nombre;
                _telefono = telefono;
            }

            public virtual string MostrarInformacion()
            {
                return $"Nombre: {_nombre} | Teléfono: {_telefono}";
            }
        }
    }

