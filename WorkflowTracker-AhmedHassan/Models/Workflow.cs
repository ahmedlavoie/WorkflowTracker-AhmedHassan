namespace WorkflowTracker_AhmedHassan.Models
{
    public class Workflow
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public List<WorkflowStep> Steps { get; set; } = new();
    }
}
