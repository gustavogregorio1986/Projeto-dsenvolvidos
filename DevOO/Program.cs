using DevOO.Control;
using DevOO.Entidade;

Valor valor = new Valor();
valor.Numero = 32;

Console.WriteLine("O numero é: " + valor.Numero);

ControlaValor controlaValor = new ControlaValor();
controlaValor.ParOuImpar(valor);