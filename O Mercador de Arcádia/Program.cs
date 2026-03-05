using System.Threading;
class Program
{
    public static void Main()
    {
        ItemMagico im = new ItemMagico("OI", 25, 1);
        ArmaMagica am = new ArmaMagica("Espada Flamejante", 100, 15, 1, RaridadeItens.Lendario);
        Pocao pocao = new Pocao("Poção de cura", 27, "Cura", 1, RaridadeItens.Epico);
        PergaminhoMagico pm = new PergaminhoMagico("Pergaminho de Fogo", 50, "Bola de Fogo", 1, RaridadeItens.Raro);
        Loja loja = new Loja();
        Menu menu = new Menu();



        //Console.ForegroundColor = ConsoleColor.DarkYellow;
        //Console.WriteLine("═══════════════════════════════════════════");
        //Console.WriteLine("        *  Guilda dos Mercadores *       ");
        //Console.WriteLine("═══════════════════════════════════════════\n");

        //Console.ForegroundColor = ConsoleColor.Gray;
        //Console.WriteLine(" Olá, mercador aventureiro!");
        //Thread.Sleep(1500);
        //Console.ForegroundColor = ConsoleColor.Gray;
        //Console.WriteLine("Bem-vindo à Guilda dos Mercadores!\n");
        //Thread.Sleep(1500);

        //Console.ForegroundColor = ConsoleColor.Gray;
        //Console.WriteLine("Aqui você pode:");
        //Console.WriteLine(" - Cadastrar suas armas, poções e pergaminhos mágicos");
        //Thread.Sleep(1500);
        //Console.WriteLine(" - Conferir o estoque de itens disponíveis");
        //Thread.Sleep(1500);
        //Console.WriteLine(" - Vender ou remover itens quando quiser\n");
        //Thread.Sleep(1500);

        //Console.ForegroundColor = ConsoleColor.Gray;
        //Console.WriteLine("Então prepare-se, explore nosso reino de itens mágicos e faça bons negócios!");
        //Console.ResetColor();
        //Console.WriteLine();
        //Thread.Sleep(3000);


        menu.Iniciar();


    }
}