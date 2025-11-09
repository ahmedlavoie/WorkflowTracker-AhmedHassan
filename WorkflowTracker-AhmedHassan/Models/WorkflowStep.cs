namespace WorkflowTracker_AhmedHassan.Models
{
    public class WorkflowStep
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string StepName { get; set; } = null!;
        public string AssignedTo { get; set; } = null!;
        public string ActionType { get; set; } = null!;
        public string? NextStep { get; set; }

        //RequiresValidation added to use middleware validation on the checked steps only
        public bool RequiresValidation { get; set; } = false;
        public Guid WorkflowId { get; set; }
        public Workflow Workflow { get; set; } = null!;
    }
}
