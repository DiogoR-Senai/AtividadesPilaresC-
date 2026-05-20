using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class Professor : Pessoa
    {
        public decimal Salario { get; set; }

        public override void Apresentar(){
            
            Console.WriteLine($"Nome: {Nome} Idade: {Idade} e meu salario é {Salario}");
        }
    }
}