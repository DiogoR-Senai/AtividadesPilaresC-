using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class Pedido
    {
        public decimal Valor { get; set; }

        public virtual void CalcularEntrega()
        {
            Console.WriteLine("O tipo de Entrega!");
        }
    }
}