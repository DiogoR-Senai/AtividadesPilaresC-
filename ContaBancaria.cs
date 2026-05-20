using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class ContaBancaria
    {
        public int Numero { get; set; }
        public string Titular { get; set; } = string.Empty;
        protected decimal Saldo { get; set; }

        public void Depositar(decimal valor){
            Saldo += valor;
        }
        public virtual void Sacar(decimal valor){
            Saldo -= valor;
        }
    }
}