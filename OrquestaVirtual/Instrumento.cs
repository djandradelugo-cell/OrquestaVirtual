using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrquestaVirtual
{
    class Instrumento
    {
        private string modelo;

        public string Modelo
        {
            get { return modelo; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    modelo = value;
                }
            }
        }

        public Instrumento(string modelo)
        {
            Modelo = modelo;
        }

        public virtual string TocarNota()
        {
            return $"El instrumento {Modelo} está tocando una nota.";
        }
    }
}