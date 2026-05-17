using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class Cagnotte
{
    public int CagnotteId { get; set; }
    
    [Required(ErrorMessage = "Le titre est obligatoiree")]
    public string Titre { get; set; }
    
    [DataType(DataType.MultilineText)]
    public string Description { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "La somme doit être positive")]
    public int SommeDemandee { get; set; }
    
    [DataType(DataType.Date)]
    public DateTime DateLimite { get; set; }
    
    public string? Photo { get; set; }
    public TypeCagnotte Type { get; set; }
    
    // Clé étrangère vers Entreprise
    public int EntrepriseId { get; set; }
    public Entreprise Entreprise { get; set; }
    
    public ICollection<Participation> Participations { get; set; }
}