namespace VeterinerRandevuSistemi.DTOs;

public class VeterinerDto
{
    public int Id { get; set; }
    public string? Ad { get; set; }
    public string? Soyad { get; set; }
    public string? Ozgecmis { get; set; }
    public int KlinikId { get; set; }
    public string? KlinikAdi { get; set; }
}

public class VeterinerUzmanlikDto
{
    public int Id { get; set; }
    public string? Ad { get; set; }
}

public class VeterinerHizmetDto
{
    public int Id { get; set; }
    public string? Ad { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
}

public class VeterinerDetayDto
{
    public VeterinerDto Veteriner { get; set; } = new();
    public List<VeterinerUzmanlikDto> Uzmanliklar { get; set; } = new();
    public List<VeterinerHizmetDto> Hizmetler { get; set; } = new();
}