namespace Rafael_Vasconcelos_PB_TP5.Models;

public abstract class MetaBase
{
    public Guid Id { get; set; }
    public string Nome { get; set; }

    public decimal ValorAlvo { get; set; }
    public DateTime Prazo { get; set; }
    public DateTime DataCriacao { get; set; }

    public Guid UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}