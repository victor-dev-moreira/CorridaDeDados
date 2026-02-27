using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorridaDeDados
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Jogador jogador = new Jogador();
            Random random = new Random();

            int dado;
            int pontosMaquina = 0;
            
            int comecoJogo = 0;
            Console.WriteLine("Vamos Comecar um jogo de Corrida De Dados?");
            Console.Write("Digite 1 para comecar ou 2 para desistir: ");
            comecoJogo = int.Parse(Console.ReadLine());


            if (comecoJogo == 1) { 

                Console.WriteLine("Jogador X Maquina");
                Console.WriteLine("Vamos comecar pelo basico");
                Console.WriteLine("-------------------------");


                Console.Write("Me diga seu nome jogador: ");
                jogador.Nome = Console.ReadLine();
                Console.WriteLine("-------------------------");
                Console.WriteLine("Jogador: " + jogador.Nome);                
                Console.WriteLine("Pontos: " + jogador.Pontos);

                Console.WriteLine(jogador.Nome + ", Vou deixar você comecar!");
                Console.WriteLine("Jogue o dado aí vamos comecar a brincadeira!");


                while (jogador.Pontos < 30 && pontosMaquina < 30) {

                    Console.WriteLine("-------------------------");
                    Console.WriteLine("(Aperte enter para jogar o dado)");

                    Console.ReadKey();
                    dado = random.Next(1, 6);
                    Console.WriteLine("Dado: " + dado);
                    jogador.Pontos += dado;
                    Console.WriteLine(jogador.Nome + ", Você está na posicão " + jogador.Pontos);

                    Console.WriteLine("-------------------------");
                    Console.WriteLine("Agora jogue o dado para mim");

                    Console.ReadKey();

                    dado = random.Next(1, 6);
                    Console.WriteLine("Dado: " + dado);
                    pontosMaquina += dado;

                    Console.WriteLine("Eu estou na posicão " + pontosMaquina);

                    if(jogador.Pontos >= 30)
                    {
                        Console.WriteLine("-------------------------");
                        Console.WriteLine(jogador.Nome + (", Parabens, dessa vez eu deixei você ganhar!"));
                    }
                    if(pontosMaquina >= 30)
                    {
                        Console.WriteLine("-------------------------");
                        Console.WriteLine("Eu sou o proprio dado, é claro que eu ganhei!");
                    }

                }



            }
            else if(comecoJogo != 1)
            {
                Console.WriteLine("Poxa Desistiu no comeco?");
            }

            Console.ReadKey();
        }
    }
}
