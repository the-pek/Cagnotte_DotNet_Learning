namespace Domain.Entities;

public class Participant
{
    public int ParticipantId { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public string MailParticipant { get; set; }
    
    public ICollection<Participation>  Participations { get; set; }
}