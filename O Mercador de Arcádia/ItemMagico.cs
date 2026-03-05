using System.Security.Cryptography.X509Certificates;

public class ItemMagico
{

    private string nome;
    private double preco;
    private int quantidade;
    private RaridadeItens raridade;
    private static int contador = 0;
    private int id ;

    public int ID => id;

    public ItemMagico(string nome, double preco, int quantidade, RaridadeItens raridade = RaridadeItens.Indefinido)
    {

        contador++;
        this.id = contador;

        SetNome(nome);
        SetPreco(preco);
        SetQuantidade(quantidade);
        this.raridade = raridade;
    }

    public RaridadeItens GetRaridade() { return raridade; }
    public string GetNome() { return this.nome; }
    public int GetQuantidade() { return this.quantidade; }
    public double GetPreco() { return this.preco; }


    public void SetRaridade(RaridadeItens raridade) { this.raridade = raridade; }
    public void SetNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome inválido!");
        }
        else
        {
            this.nome = nome;
        }
    }

    public void SetQuantidade(int quantidade)
    {
        if (quantidade < 0)
        {
            this.quantidade = 0;
            Console.WriteLine("A quantidade não pode ser negativa");
        }
        else
        {
            this.quantidade = quantidade;
        }
    }
    public void SetPreco(double preco)
    {
        if (preco <= 0)
        {
            Console.WriteLine("Preço deve ser maior que 0");//
        }
        else
        {
            this.preco = preco;
        }
    }

    public virtual void ToString()
    {
       
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write($"ID: ");
        Console.ResetColor();
        Console.Write($"{ID} | ");

       
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write("NOME: ");
        Console.ResetColor();
        Console.Write($"{nome} | ");
        

        
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.Write("QTD: ");
        Console.ResetColor();
        Console.Write($"{quantidade} | ");

        
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("PREÇO BASE: ");
        Console.ResetColor();
        Console.Write($"{preco:C2} | ");

        // Raridade em cor específica
        switch (raridade)
        {
            case RaridadeItens.Comum:
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
            case RaridadeItens.Raro:
                Console.ForegroundColor = ConsoleColor.Magenta;
                break;
            case RaridadeItens.Epico:
                Console.ForegroundColor = ConsoleColor.Green;
                break;
            case RaridadeItens.Lendario:
                Console.ForegroundColor = ConsoleColor.Yellow; 
                break;
            case RaridadeItens.Divino:
                Console.ForegroundColor = ConsoleColor.DarkYellow; 
                break;
            default:
                Console.ForegroundColor = ConsoleColor.White;
                break;
        }
        
        Console.Write($"RARIDADE: {raridade} | ");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("PREÇO FINAL: ");
        Console.ResetColor();
        Console.WriteLine($"{CalcularPrecoFinal():C2}");

       
        Console.ResetColor();
    }

    public virtual double CalcularPrecoFinal()
    {
        return preco;
    }
}