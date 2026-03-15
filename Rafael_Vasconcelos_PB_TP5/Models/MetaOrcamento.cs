namespace Rafael_Vasconcelos_PB_TP5.Models;

public class MetaOrcamento : MetaBase
{
    public decimal TetoMensal { get; set; }

    public Guid? CategoriaAlvoId { get; set; }
    public Categoria? CategoriaAlvo { get; set; }
}