namespace VeterinerRandevuSistemi.DTOs;

public class MusaitVeterinerDto
{
    public int Id { get; set; }
    public string? Ad { get; set; }
    public string? Soyad { get; set; }
    public int KlinikId { get; set; }
    public string? KlinikAdi { get; set; }
}

public class MusaitlikDto
{
    public int HizmetId { get; set; }
    public string? HizmetAdi { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public int MusaitVeterinerSayisi { get; set; }
    public List<MusaitVeterinerDto> Veterinerler { get; set; } = new();
    public string? Mesaj { get; set; }
}