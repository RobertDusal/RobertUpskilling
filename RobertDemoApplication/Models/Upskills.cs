namespace RobertDemoApplication.Models
{
    public class Upskills
    {
        public int Id { get; set; }

        public string? ParticipantName { get; set; }

        public string? TrainingTitle { get; set; }

        public DateOnly UpdateDate { get; set; }

        public string? Progress { get; set; }

        public string? Status { get; set; }
    }
}
