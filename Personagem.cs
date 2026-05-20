using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Exercicios
{
    public class Personagem
    {
        public string Nome { get; set; } = string.Empty;
        public int vida { get; set; }
        public int Ataque { get; set; }

        public virtual void Habilidade()
        {
            Console.WriteLine("Cada classe Possui Um Bonus de classe!");
        }
    }
}