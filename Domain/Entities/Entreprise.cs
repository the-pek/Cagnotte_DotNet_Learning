namespace Domain.Entities;

public class Entreprise
{
    public int EntrepriseId { get; set; }
    public string NomEntreprise { get; set; }
    public string AdresseEntreprise { get; set; }
    public string MailEntreprise { get; set; }
    
    public ICollection<Cagnotte> Cagnottes { get; set; }
}