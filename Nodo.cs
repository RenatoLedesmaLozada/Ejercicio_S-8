using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3_S8
{
    public class Nodo
    {
        public string dato;
        public Nodo siguiente;

        public Nodo(string valor)
        {
            dato = valor;
            siguiente = null;
        }
    }
}
