using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorridaDeDados
{
    internal class Jogador
    {
        public string Nome;
        public int Pontos = 0;

        public void Jogador1(int pontos, string nome)
        {
            Pontos += pontos;
            Nome += nome;
        }

    }
}
