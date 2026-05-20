using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class PedidoInternacional : Pedido
    {
        public override void CalcularEntrega()
        {
            Console.WriteLine($"O Valor Com Pedido Internacional: {Valor += 50}");
        }
    }
}