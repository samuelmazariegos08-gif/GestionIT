namespace GestionIT.Options;

public class CorreoOptions
{
    public bool Habilitado { get; set; }
    public string Host { get; set; } = string.Empty;
    public int Puerto { get; set; } = 25;
    public bool UsaSsl { get; set; } = true;
    public string Remitente { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
}
