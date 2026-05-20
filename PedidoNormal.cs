using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class PedidoNormal : Pedido
    {
        public override void CalcularEntrega()
        {
            Console.WriteLine($"O Valor Com Pedido Normal: {Valor += 10}");
        }
    }
}