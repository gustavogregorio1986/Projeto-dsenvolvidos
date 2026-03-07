using DevOO.Entidade;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevOO.Control
{
    public class ControlaValor
    {
        public void ParOuImpar(Valor valor)
        {
            if (valor.Numero % 2 == 0)
            {
                Console.WriteLine("Numero par: " + valor.Numero);
            }
            else
            {
                Console.WriteLine("Numero impar: " + valor.Numero);
            }
        }
    }
}
