using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace heranca.Model
{
    public class PessoaPJ : Pessoa
    {
        public string Cnpj { get; set; }

        public PessoaPJ(string nome, string email, string cpnj)
            :base(nome, email)
        {
            this.Cnpj = cpnj;
        }

        public override string ToString()
        {
            return base.ToString() + "," + Cnpj;
        }
    }
}
