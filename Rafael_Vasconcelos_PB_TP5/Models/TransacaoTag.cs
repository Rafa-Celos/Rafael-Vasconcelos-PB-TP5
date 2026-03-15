namespace Rafael_Vasconcelos_PB_TP5.Models;

public class TransacaoTag
{
    public Guid TransacaoId { get; set; }
    public Transacao? Transacao { get; set; }

    public Guid TagId { get; set; }
    public Tag? Tag { get; set; }
}