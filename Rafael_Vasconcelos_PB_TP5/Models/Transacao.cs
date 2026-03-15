namespace Rafael_Vasconcelos_PB_TP5.Models;

public enum TipoTransacao {Receita, Despesa}

public class Transacao
{
    public Guid Id { get; set; }
    public decimal Valor { get; set; }
    public DateTime Data { get; set; }
    public TipoTransacao Tipo { get; set; }
    public DateTime DataCriacao { get; set; }

    public Guid UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public Guid CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public Guid? ContaId { get; set; }
    public Conta? Conta { get; set; }

    public ICollection<TransacaoTag> Tags { get; set; } = new List<TransacaoTag>();
}