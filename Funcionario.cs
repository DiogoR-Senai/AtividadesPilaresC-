using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class Funcionario
    {
        public string Nome { get; set; } = string.Empty;
        public decimal Salario { get; set; }

        public virtual void Apresentar(){
            Console.WriteLine($"Nome: {Nome}, Salario: {Salario}");
        }   
    }
}