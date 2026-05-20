using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class Pessoa
    {
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }

        public virtual void Apresentar(){
            
            Console.WriteLine($"Nome: {Nome} Idade: {Idade}");
        }
    }
}