using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class ContaCorrente : ContaBancaria
    {    
        public override void Sacar(decimal valor){
            Saldo -= (valor/1.10M);
        }
    }
}