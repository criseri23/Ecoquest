namespace EcoQuestAPI.Models;

public class Usuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int Nivel { get; set; } = 1;

    public int Experiencia { get; set; } = 0;

    public int Monedas { get; set; } = 0;
}