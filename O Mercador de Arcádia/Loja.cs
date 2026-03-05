using System.Collections.Generic;


public class Loja
{
    private List<ItemMagico> estoque = new List<ItemMagico>();
    
    public void AdicionarItem(ItemMagico item)
    {
        estoque.Add(item);
        Console.WriteLine("");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Item '{item.GetNome()}' adicionado à Loja!");
        Thread.Sleep(2000);
        Console.ResetColor();
    }
    public void RemoverItem(int id)
    {
        
        ItemMagico itemParaRemover = estoque.Find(item => item.ID == id);

        if (itemParaRemover != null)
        {
            estoque.Remove(itemParaRemover);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Item '{itemParaRemover.GetNome()}' removido com sucesso!");
            Thread.Sleep(1000);
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Nenhum item encontrado com ID {id}.");
            Console.ResetColor();
        }
    }

    public void ComprarItem(int id, ref double saldo)
    {
        ItemMagico item = estoque.Find(i => i.ID == id);

        if (item == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Item não encontrado.");
            Console.ResetColor();
            return;
        }

        double precoFinal = item.CalcularPrecoFinal();

        if (saldo < precoFinal)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Saldo insuficiente para comprar este item.");
            Console.ResetColor();
            return;
        }

        saldo -= precoFinal;
        estoque.Remove(item);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Você comprou {item.GetNome()} por {precoFinal:C}");
        Console.WriteLine($"Saldo restante: {saldo:C}");
        Console.ResetColor();
    }




    public void ListarItens()
    {
        Console.WriteLine("\n╔════════════════════════════════════╗");
        Console.WriteLine("║     ESTOQUE DA LOJA ARCÁDIA        ║");
        Console.WriteLine("╔════════════════════════════════════╗\n");

        if(estoque.Count == 0)
        {
            Console.WriteLine("O estoque está vazio.\n");
            return;
        }

        foreach (var item in estoque)
        {
            item.ToString(); 
            Console.WriteLine(); 
        }
    }



}
