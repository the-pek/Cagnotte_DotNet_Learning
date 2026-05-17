namespace Domain.Entities;

public class Participation
{
    public int CagnotteFk { get; set; }
    public int ParticipationFk { get; set; }
    
    public int Montant { get; set; }
    
    public Cagnotte  Cagnotte { get; set; }
    public Participant Participant { get; set; }
}