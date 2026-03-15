namespace Rafael_Vasconcelos_PB_TP5.Models;

public class Notificacao
{
    public Guid Id { get; set; }
    public string Mensagem { get; set; }
    public DateTime DataEnvio { get; set; }
    public bool Lida { get; set; }
}