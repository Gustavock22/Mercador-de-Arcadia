public class ArmaMagica : ItemMagico
{
    private int dano;

    public ArmaMagica(string nome, double preco, int dano, int quantidade, RaridadeItens raridade = RaridadeItens.Indefinido) : base(nome, preco, quantidade, raridade)
    {
        
        SetDano(dano);
    }

    public int GetDano() { return this.dano; }  
    public void SetDano(int dano)
    {
        if (dano <= 0)
        {
            Console.WriteLine("Dano deve ser maior que 0");
        }
        else
        {
            this.dano = dano;
        }
    }

    public override void ToString()
    {
        base.ToString();
        Console.WriteLine($"DANO: {dano}");
    }
    public override double CalcularPrecoFinal()
    {
        return base.CalcularPrecoFinal() * 1.05;

    }

}