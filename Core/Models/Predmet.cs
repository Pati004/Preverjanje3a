namespace Core.Models;

public class Predmet
{
    public string SifraPredmeta { get; set; } = "";
    public string NazivPredmeta { get; set; } = "";
    public int Kreditne { get; set; }
    public int Ocena { get; set; }   // 1..10
}