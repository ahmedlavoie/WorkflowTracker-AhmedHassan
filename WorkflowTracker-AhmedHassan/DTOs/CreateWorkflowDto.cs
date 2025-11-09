namespace WorkflowTracker_AhmedHassan.DTOs
{
    public class CreateWorkflowDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public List<CreateWorkflowStepDto> Steps { get; set; } = new();
    }

    public class CreateWorkflowStepDto
    {
        public string StepName { get; set; } = null!;
        public string AssignedTo { get; set; } = null!;
        public string ActionType { get; set; } = null!;
        public string? NextStep { get; set; }
        public bool RequiresValidation { get; set; } = false;
    }
}
