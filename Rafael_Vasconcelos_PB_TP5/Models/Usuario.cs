namespace Rafael_Vasconcelos_PB_TP5.Models;

public class Usuario
{
    public Guid Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Senha { get; set; }
    public DateTime DataCadastro { get; set; }
    public bool Ativo { get; set; }

    public ICollection<Conta> Contas { get; set; } = new List<Conta>();
    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
    public ICollection<MetaBase> Metas { get; set; } = new List<MetaBase>();
}