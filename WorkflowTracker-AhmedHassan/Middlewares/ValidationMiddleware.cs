using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WorkflowTracker_AhmedHassan.Data;
using WorkflowTracker_AhmedHassan.DTOs;
using WorkflowTracker_AhmedHassan.Models;


namespace WorkflowTracker_AhmedHassan.Middlewares
{
    public class ValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ValidationMiddleware> _logger;

        public ValidationMiddleware(RequestDelegate next, ILogger<ValidationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext db)
        {
            if (context.Request.Path.StartsWithSegments("/v1/processes/execute", StringComparison.OrdinalIgnoreCase)
                && context.Request.Method == HttpMethods.Post)
            {
                context.Request.EnableBuffering();
                using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;

                try
                {
                    var dto = JsonSerializer.Deserialize<ExecuteStepDto>(body, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (dto != null)
                    {
                        var process = await db.Processes
                            .Include(p => p.Workflow)
                            .ThenInclude(w => w.Steps)
                            .FirstOrDefaultAsync(p => p.Id == dto.ProcessId);

                        if (process != null)
                        {
                            var wfStep = process.Workflow.Steps.FirstOrDefault(s => s.StepName == dto.StepName);
                            if (wfStep != null && wfStep.RequiresValidation)
                            {
                                // simple validation simulation: reject if PerformedBy value containing the word bad such as  (bad_user) :D
                                bool isValid = !dto.PerformedBy.Contains("bad", StringComparison.OrdinalIgnoreCase);

                                _logger.LogInformation("Validating step '{StepName}' by {User} -> {Result}",
                                    dto.StepName, dto.PerformedBy, isValid ? "PASS" : "FAIL");

                                if (!isValid)
                                {
                                    context.Response.StatusCode = 400;
                                    await context.Response.WriteAsJsonAsync(new
                                    {
                                        error = "External validation failed",
                                        details = $"User '{dto.PerformedBy}' failed validation for step '{dto.StepName}'"
                                    });
                                    return;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error parsing request in ValidationMiddleware");
                }
            }

            await _next(context);
        }
    }
    public static class ValidationMiddlewareExtensions
    {
        public static IApplicationBuilder UseValidationMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ValidationMiddleware>();
        }
    }
}
