namespace WorkflowTracker_AhmedHassan.Models
{
    public class Process
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid WorkflowId { get; set; }
        public Workflow Workflow { get; set; } = null!;
        public string Initiator { get; set; } = null!;
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Active";
        public List<ProcessStep> Steps { get; set; } = new();
    }
}
