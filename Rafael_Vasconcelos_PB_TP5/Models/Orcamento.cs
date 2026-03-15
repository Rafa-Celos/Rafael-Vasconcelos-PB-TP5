namespace Rafael_Vasconcelos_PB_TP5.Models;

public class Orcamento
{
    public Guid Id { get; set; }

    public Guid CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public decimal ValorLimite { get; set; }

    public DateTime DataOrcamento { get; set; }

}