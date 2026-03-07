using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace heranca.Model
{
    public class Pessoa
    {
        public string Nome { get; set; }

        public string Email { get; set; }

        public Pessoa()
        {
            
        }

        public Pessoa(string nome, string email)
        {
            this.Nome = nome;
            this.Email = email;
        }

        public override string ToString()
        {
            return this.Nome + "," + this.Email;
        }
    }
}
