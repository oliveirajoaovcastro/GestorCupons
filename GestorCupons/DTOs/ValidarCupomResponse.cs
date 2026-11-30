namespace GestorCupons.DTOs;

public class ValidarCupomResponse
{
    public bool Valido { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public int PercentualDesconto { get; set; }
    public string Mensagem { get; set; } = string.Empty;
}