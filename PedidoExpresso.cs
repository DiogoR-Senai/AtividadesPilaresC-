using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class PedidoExpresso : Pedido
    {
        public override void CalcularEntrega()
        {
            Console.WriteLine($"O Valor Com Pedido Express: {Valor += 25}");
        }
    }
}