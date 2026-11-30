namespace GestorCupons.DTOs;

public class ValidarCupomRequest
{
    public string Codigo { get; set; } = string.Empty;
    public int IdAgencia { get; set; }
}