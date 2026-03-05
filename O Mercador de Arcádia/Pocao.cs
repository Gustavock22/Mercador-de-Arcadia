public class Pocao : ItemMagico
{
    private string efeito;

    public Pocao(string nome, double preco, string efeito, int quantidade, RaridadeItens raridade = RaridadeItens.Indefinido) : base(nome, preco, quantidade, raridade)
    {
        SetEfeito(efeito);

    }

    public string GetEfeito() { return this.efeito; }
    public void SetEfeito(string efeito)
    {
        if (string.IsNullOrWhiteSpace(efeito))
        {
            Console.WriteLine("Efeito inválido!");
        }
        else
        {
            this.efeito = efeito;
        }
    }
    public override void ToString()
    {
        base.ToString();
        Console.WriteLine($"EFEITO: {efeito}");
        Console.WriteLine("DESCONTO: 10%");
    }
    public override double CalcularPrecoFinal()
    {
        return base.CalcularPrecoFinal() * 0.90;
        Console.WriteLine("TAXA DE FORJA: 5%");
    }


}