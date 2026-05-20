using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class Gerente : Funcionario
    {
        public decimal CalcularSalario(){
            return Salario = Salario * 1.20M;
        }
        public override void Apresentar(){
            
            Console.WriteLine($"Nome: {Nome} Salario: {CalcularSalario()}");
        }
    }
}