using System.Security.Cryptography;
using System.Threading;

bool continua = true;

while (continua)
{

    int player = 0;
    int pc = 0;
    int meta = 30;
    int dado = 0;



    Console.Clear();
    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
    Console.WriteLine("Bem vindo ao Jogo da corrida.");
    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");

    while (player < meta && pc < meta)
    {

        Console.WriteLine("\nDigite ENTER para sortear o dado.");

        Console.ReadLine();

        do
        {

            dado = RandomNumberGenerator.GetInt32(1, 7);
            player = player + dado;

            Console.WriteLine($"Você andou {dado} casas. Casa atual: {player}.");

            if (player == 5 || player == 10 || player == 15)
            {
                Console.WriteLine("\nVocê caiu na casa especial, avance 3 casas.");
                player = player + 3;
                Console.WriteLine($"Casa atual: {player}");
            }
            else if (player == 7 || player == 13 || player == 20)
            {
                Console.WriteLine("\nQue pena, você caiu na casa de recuo, volte 2 casas");
                player = player - 2;
                Console.WriteLine($"Casa atual: {player}");
            }
            if (dado == 6 && player < meta)
            {
                Console.WriteLine("\nVocê tirou 6, ganhou uma rodada extra. Jogue novamente.");

            }

        }
        while (dado == 6 && pc < meta);

        if (player >= meta)
            break;

        Console.WriteLine("\nVez do computador...\n");

        Thread.Sleep(1000);

        do
        {

            dado = RandomNumberGenerator.GetInt32(1, 7);
            pc = pc + dado;

            Console.WriteLine($"O Compudador andou {dado} casas, Casa atual: {pc}.");

            if (pc == 5 || pc == 10 || pc == 15)
            {
                Console.WriteLine("\nO Compudador caiu na casa especial, avance 3 casas.");
                pc = pc + 3;
                Console.WriteLine($"Casa atual: {pc}");
            }
            else if (pc == 7 || pc == 13 || pc == 20)
            {
                Console.WriteLine("\nO Compudador caiu na casa de recuo, volte 2 casas");
                pc = pc - 2;
                Console.WriteLine($"Casa atual: {pc}");
            }
            if (dado == 6 && pc < meta)
            {
                Console.WriteLine("\nO Compudador 6, ganhou uma rodada extra. Jogue novamente.");

            }

        }
        while (dado == 6 && pc < meta);

        if (pc >= meta)
            break;

    }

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

Console.WriteLine("\nDeseja jogar novamente? (S/N)");
    string resposta = Console.ReadLine().ToUpper();

    if (resposta != "S")
    {
        continua = false;
        Console.WriteLine("\nObrigado por jogar! Até a próxima.");
    }
}
