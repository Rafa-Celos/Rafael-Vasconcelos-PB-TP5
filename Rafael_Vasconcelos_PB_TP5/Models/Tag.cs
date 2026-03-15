namespace Rafael_Vasconcelos_PB_TP5.Models;

public class Tag
{
    public Guid Id { get; set; }
    public string Nome { get; set; }

    public ICollection<TransacaoTag> Transacoes { get; set; } = new List<TransacaoTag>();
}