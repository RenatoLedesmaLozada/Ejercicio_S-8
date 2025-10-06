using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3_S8
{
    public class Cola
    {
        private Nodo frente;
        private Nodo final;

        public Cola()
        {
            frente = null;
            final = null;
        }

        public bool Vacia()
        {
            return frente == null;
        }

        public void Encolar(string valor)
        {
            Nodo nuevo = new Nodo(valor);
            if (Vacia())
            {
                frente = nuevo;
                final = nuevo;
            }
            else
            {
                final.siguiente = nuevo;
                final = nuevo;
            }
        }

        public string Desencolar()
        {
            if (Vacia())
                throw new System.InvalidOperationException("La cola está vacía.");

            string valor = frente.dato;
            frente = frente.siguiente;
            return valor;
        }

        public List<string> Mostrar()
        {
            List<string> lista = new List<string>();
            Nodo actual = frente;
            while (actual != null)
            {
                lista.Add(actual.dato);
                actual = actual.siguiente;
            }
            return lista;
        }
    }
}
