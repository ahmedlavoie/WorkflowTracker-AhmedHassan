using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkflowTracker_AhmedHassan.Data;
using WorkflowTracker_AhmedHassan.DTOs;
using WorkflowTracker_AhmedHassan.Models;


namespace WorkflowTracker_AhmedHassan.Controllers
{
    [ApiController]
    [Route("v1/workflows")]
    public class WorkflowsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public WorkflowsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateWorkflowDto dto)
        {
            var workflow = new Workflow
            {
                Name = dto.Name,
                Description = dto.Description,
                Steps = dto.Steps.Select(s => new WorkflowStep
                {
                    StepName = s.StepName,
                    AssignedTo = s.AssignedTo,
                    ActionType = s.ActionType,
                    NextStep = s.NextStep,
                    RequiresValidation = s.RequiresValidation
                }).ToList()
            };

            _db.Workflows.Add(workflow);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = workflow.Id }, workflow);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var workflow = await _db.Workflows.Include(w => w.Steps).FirstOrDefaultAsync(w => w.Id == id);
            if (workflow == null) return NotFound();
            return Ok(workflow);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var workflows = await _db.Workflows.Include(w => w.Steps).ToListAsync();
            return Ok(workflows);
        }
    }
}
