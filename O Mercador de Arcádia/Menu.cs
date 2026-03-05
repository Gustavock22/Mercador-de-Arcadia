using System;
using System.Runtime.CompilerServices;
using System.Threading;

public class Menu
{
    public void Iniciar()
    {
        Loja loja = new Loja();
        bool continuar = true;


        while (continuar)
        {
            Console.Clear();


            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=====================================");
            Console.WriteLine("      LOJA DE ITENS MÁGICOS");
            Console.WriteLine("=====================================");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("1 - Cadastrar Arma");
            Console.WriteLine("2 - Cadastrar Poção");
            Console.WriteLine("3 - Cadastrar Pergaminho");
            Console.WriteLine("4 - Listar Itens");
            Console.WriteLine("5 - Vender/Remover Item");
            Console.WriteLine("6 - Virar comprador");
            Console.WriteLine("0 - Sair");
            Console.ResetColor();
            Console.Write("\nEscolha uma opção: ");

            string opcao = Console.ReadLine();

            Console.Clear();


            switch (opcao)
            {
                case "1":
                    CadastrarArma(loja);
                    Thread.Sleep(1000);
                    break;
                case "2":
                    CadastrarPocao(loja);
                    Thread.Sleep(1000);
                    break;
                case "3":
                    CadastrarPergaminho(loja);
                    Thread.Sleep(1000);
                    break;
                case "4":
                    loja.ListarItens();
                    Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                    break;
                case "5":
                    RemoverItem(loja);
                    Thread.Sleep(1000);
                    break;
                case "6":
                    Comprador(loja);
                    Thread.Sleep(1000);
                    break;
                case "0":
                    continuar = false;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Saindo da loja... Até logo!");
                    Console.ResetColor();
                    Thread.Sleep(1000);
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opção inválida!");
                    Console.ResetColor();
                    Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static void CadastrarArma(Loja loja)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=== CADASTRAR ARMA ===");
        Console.ResetColor();

        Console.Write("Nome da Arma: ");
        string nome = Console.ReadLine();
        Console.Write("Preço: ");
        double preco = double.Parse(Console.ReadLine());
        Console.Write("Dano: ");
        int dano = int.Parse(Console.ReadLine());
        Console.Write("Quantidade: ");
        int qtd = int.Parse(Console.ReadLine());
        Console.Write("Raridade (Comum, Raro, Epico, Lendario, Divino): ");
        RaridadeItens raridade = Enum.Parse<RaridadeItens>(Console.ReadLine(), true);

        loja.AdicionarItem(new ArmaMagica(nome, preco, dano, qtd, raridade));

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nArma '{nome}' cadastrada com sucesso!");
        Console.ResetColor();
    }

    private static void CadastrarPocao(Loja loja)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=== CADASTRAR POÇÃO ===");
        Console.ResetColor();

        Console.Write("Nome da Poção: ");
        string nome = Console.ReadLine();
        Console.Write("Preço: ");
        double preco = double.Parse(Console.ReadLine());
        Console.Write("Efeito: ");
        string efeito = Console.ReadLine();
        Console.Write("Quantidade: ");
        int qtd = int.Parse(Console.ReadLine());
        Console.Write("Raridade (Comum, Raro, Epico, Lendario, Divino): ");
        RaridadeItens raridade = Enum.Parse<RaridadeItens>(Console.ReadLine(), true);

        loja.AdicionarItem(new Pocao(nome, preco, efeito, qtd, raridade));

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nPoção '{nome}' cadastrada com sucesso!");
        Console.ResetColor();
    }

    private static void CadastrarPergaminho(Loja loja)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=== CADASTRAR PERGAMINHO ===");
        Console.ResetColor();

        Console.Write("Nome do Pergaminho: ");
        string nome = Console.ReadLine();
        Console.Write("Preço: ");
        double preco = double.Parse(Console.ReadLine());
        Console.Write("Feitiço: ");
        string feitico = Console.ReadLine();
        Console.Write("Quantidade: ");
        int qtd = int.Parse(Console.ReadLine());
        Console.Write("Raridade (Comum, Raro, Epico, Lendario, Divino): ");
        RaridadeItens raridade = Enum.Parse<RaridadeItens>(Console.ReadLine(), true);

        loja.AdicionarItem(new PergaminhoMagico(nome, preco, feitico, qtd, raridade));

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nPergaminho '{nome}' cadastrado com sucesso!");
        Console.ResetColor();
    }


    private static void RemoverItem(Loja loja)
    {
        loja.ListarItens();

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=== REMOVER ITEM ===");
        Console.ResetColor();

        Console.Write("Digite o ID do item para vender/remover: ");
        int id = int.Parse(Console.ReadLine());
        loja.RemoverItem(id);
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
    }

    private static void ComprarItem(Loja loja, ref double saldo)
    {

        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=== COMPRAR ITEM ===");
        Console.ResetColor();
        Console.Write("Digite o ID do item para comprar: ");
        int id = int.Parse(Console.ReadLine());
        loja.ComprarItem(id, ref saldo);
        Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
    }

    private static void Comprador(Loja loja)
    {
        double saldo = 0;
        bool saldoValido = false;

        while (!saldoValido)
        {
            Console.Write("Digite seu saldo: ");
            saldo = double.Parse(Console.ReadLine());

            if (saldo < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("O saldo não pode ser negativo.");
                Console.ResetColor();
            }
            else
            {
                saldoValido = true;
            }
        }

        bool continuar = true;

        while (continuar)
        {
            Console.Clear();
            Console.WriteLine($"Saldo atual: {saldo:C}\n");

            Console.WriteLine("1 - Comprar Item");
            Console.WriteLine("2 - Voltar");
            Console.Write("\nEscolha uma opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    loja.ListarItens();
                    Console.Write("\nDigite o ID do item: ");
                    int id = int.Parse(Console.ReadLine());
                    loja.ComprarItem(id, ref saldo);
                    Console.WriteLine("\nPressione qualquer tecla...");
                    Console.ReadKey();
                    break;

                case "2":
                    continuar = false;
                    break;
            }
        }
    }


}

