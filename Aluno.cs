using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class Aluno : Pessoa
    {
        public double Nota { get; set; }
        
        public override void Apresentar(){
            
        Console.WriteLine($"Nome: {Nome} Idade: {Idade} e minha nota é {Nota}");
        }
    }

    
}