using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkflowTracker_AhmedHassan.Data;
using WorkflowTracker_AhmedHassan.DTOs;
using WorkflowTracker_AhmedHassan.Models;


namespace WorkflowTracker_AhmedHassan.Controllers
{
    [ApiController]
    [Route("v1/processes")]
    public class ProcessesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProcessesController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("start")]
        public async Task<IActionResult> Start([FromBody] StartProcessDto dto)
        {
            var workflow = await _db.Workflows.Include(w => w.Steps).FirstOrDefaultAsync(w => w.Id == dto.WorkflowId);
            if (workflow == null)
                return NotFound("Workflow not found");

            var process = new Process
            {
                WorkflowId = workflow.Id,
                Initiator = dto.Initiator,
                Status = "Active"
            };


            //to make sure i get the first step (in case sequence was not sorted in the input)
            //(the one not referenced by any other steps as NextStep)
            var allStepNames = workflow.Steps.Select(s => s.StepName).ToList();
            var pointedSteps = workflow.Steps
                .Where(s => !string.IsNullOrEmpty(s.NextStep))
                .Select(s => s.NextStep)
                .ToList();

            var firstStep = workflow.Steps
                .FirstOrDefault(s => !pointedSteps.Contains(s.StepName));

            if (firstStep != null)
            {
                process.Steps.Add(new ProcessStep
                {
                    WorkflowStepId = firstStep.Id,
                    StepName = firstStep.StepName,
                    Status = "Pending",
                    PerformedBy = ""
                });
            }

            _db.Processes.Add(process);
            await _db.SaveChangesAsync();
            return Ok(process);
        }

        [HttpPost("execute")]
        public async Task<IActionResult> Execute([FromBody] ExecuteStepDto dto)
        {
            var process = await _db.Processes
                .Include(p => p.Steps)
                .Include(p => p.Workflow)
                .ThenInclude(w => w.Steps)
                .FirstOrDefaultAsync(p => p.Id == dto.ProcessId);

            if (process == null)
                return NotFound("Process not found");

            var wfStep = process.Workflow.Steps.FirstOrDefault(s => s.StepName == dto.StepName);
            if (wfStep == null)
                return BadRequest("Step not found in workflow");

            var step = process.Steps.FirstOrDefault(s => s.StepName == dto.StepName && s.Status == "Pending");
            if (step == null)
                return BadRequest("Step already executed or invalid");

            step.PerformedBy = dto.PerformedBy;
            step.Action = dto.Action;
            step.PerformedAt = DateTime.UtcNow;
            step.Status = "Completed";
            _db.Entry(step).State = EntityState.Modified;

            var next = process.Workflow.Steps.FirstOrDefault(s => s.StepName == wfStep.NextStep);
            if (next != null)
            {
                var nextStep = new ProcessStep
                {
                    WorkflowStepId = next.Id,
                    StepName = next.StepName,
                    Status = "Pending",
                    PerformedBy = "",
                    ProcessId = process.Id
                };
                _db.ProcessSteps.Add(nextStep);
            }
            else
            {
                process.Status = "Completed";
                _db.Entry(process).State = EntityState.Modified;
            }

            await _db.SaveChangesAsync();
            return Ok(process);

        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Guid? workflow_id, [FromQuery] string? status)
        {
            var query = _db.Processes.Include(p => p.Steps).AsQueryable();

            if (workflow_id.HasValue)
                query = query.Where(p => p.WorkflowId == workflow_id.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(p => p.Status == status);

            //(same for assigned to)

            var processes = await query.ToListAsync();
            return Ok(processes);
        }
    }
}
