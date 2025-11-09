namespace WorkflowTracker_AhmedHassan.Models
{
    public class ProcessStep
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ProcessId { get; set; }
        public Process Process { get; set; } = null!;
        public Guid WorkflowStepId { get; set; }
        public WorkflowStep WorkflowStep { get; set; } = null!;
        public string StepName { get; set; } = null!;
        public string PerformedBy { get; set; } = null!;
        public string? Action { get; set; }
        public DateTime? PerformedAt { get; set; }
        public string Status { get; set; } = "Pending";
        public string? ValidationLog { get; set; }
    }
}
