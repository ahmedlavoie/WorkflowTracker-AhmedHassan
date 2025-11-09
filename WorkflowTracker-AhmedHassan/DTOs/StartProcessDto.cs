namespace WorkflowTracker_AhmedHassan.DTOs
{
    public class StartProcessDto
    {
        public Guid WorkflowId { get; set; }
        public string Initiator { get; set; } = null!;
    }
}
