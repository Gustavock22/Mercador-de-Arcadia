public class PergaminhoMagico : ItemMagico
{
    private string feitico;

    public PergaminhoMagico(string nome, double preco, string feitico, int quantidade, RaridadeItens raridade = RaridadeItens.Indefinido) : base(nome, preco, quantidade, raridade)
    {
        SetFeitico(feitico);
    }

    public string GetFeitico() { return this.feitico; }
    public void SetFeitico(string feitico)
    {
        if (string.IsNullOrWhiteSpace(feitico))
        {
            Console.WriteLine("Feitiço inválido!");
        }
        else
        {
            this.feitico = feitico;
        }
    }

    public override void ToString()
    {
        base.ToString();
        Console.WriteLine($"FEITIÇO: {feitico}");
    }

}
