namespace Rafael_Vasconcelos_PB_TP5.Models;

public enum TipoConta {Corrente, Poupanca, CartaoCredito}

public class Conta
{
    public Guid Id { get; set; }
    public string Nome { get; set; }
    public TipoConta Tipo { get; set; }
    public decimal SaldoInicial { get; set; }

    public Guid UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}