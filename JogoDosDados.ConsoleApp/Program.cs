using System.Security.Cryptography;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        bool continua = true;

        while (continua)
        {
            int player = 0;
            int pc = 0;
            int meta = 30;

            Console.Clear();
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("Bem vindo ao Jogo da corrida.");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");

            while (player < meta && pc < meta)
            {
                player = ExecutarTurnoJogador(player, meta);

                if (player >= meta)
                    break;

                pc = ExecutarTurnoComputador(pc, meta);

                if (pc >= meta)
                    break;
            }

            ExibirResultado(player, meta);

            Console.WriteLine("\nDeseja jogar novamente? (S/N)");
            string resposta = Console.ReadLine().ToUpper();

            if (resposta != "S")
            {
                continua = false;
                Console.WriteLine("\nObrigado por jogar! Até a próxima.");
            }
        }
    }

    static int ExecutarTurnoJogador(int player, int meta)
    {
        int dado;
        Console.WriteLine("\nDigite ENTER para sortear o dado.");
        Console.ReadLine();

        do
        {
            dado = RandomNumberGenerator.GetInt32(1, 7);
            player = player + dado;

            Console.WriteLine($"Você andou {dado} casas. Casa atual: {player}.");

            player = VerificarCasasEspeciais(player, "Você");

            if (dado == 6 && player < meta)
            {
                Console.WriteLine("\nVocê tirou 6, ganhou uma rodada extra. Jogue novamente.");
            }

        } while (dado == 6 && player < meta);

        return player;
    }

    static int ExecutarTurnoComputador(int pc, int meta)
    {
        int dado;
        Console.WriteLine("\nVez do computador...\n");
        Thread.Sleep(1000);

        do
        {
            dado = RandomNumberGenerator.GetInt32(1, 7);
            pc = pc + dado;

            Console.WriteLine($"O Compudador andou {dado} casas, Casa atual: {pc}.");

            pc = VerificarCasasEspeciais(pc, "O Compudador");

            if (dado == 6 && pc < meta)
            {
                Console.WriteLine("\nO Compudador 6, ganhou uma rodada extra. Jogue novamente.");
            }

        } while (dado == 6 && pc < meta);

        return pc;
    }

    static int VerificarCasasEspeciais(int posicao, string quem)
    {
        if (posicao == 5 || posicao == 10 || posicao == 15)
        {
            Console.WriteLine($"\n{quem} caiu na casa especial, avance 3 casas.");
            posicao = posicao + 3;
            Console.WriteLine($"Casa atual: {posicao}");
        }
        else if (posicao == 7 || posicao == 13 || posicao == 20)
        {
            Console.WriteLine($"\nQue pena, {quem} caiu na casa de recuo, volte 2 casas");
            posicao = posicao - 2;
            Console.WriteLine($"Casa atual: {posicao}");
        }
        return posicao;
    }

    static void ExibirResultado(int player, int meta)
    {
        if (player >= meta)
        {
            Console.WriteLine("\n~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("Parabéns, você ganhou.");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~");
        }
        else
        {
            Console.WriteLine("\n~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("Que pena, você perdeu.");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~");
        }
    }
}
