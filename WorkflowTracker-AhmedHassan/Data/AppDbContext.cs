using Microsoft.EntityFrameworkCore;
using WorkflowTracker_AhmedHassan.Models;

namespace WorkflowTracker_AhmedHassan.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Workflow> Workflows { get; set; }
        public DbSet<WorkflowStep> WorkflowSteps { get; set; }
        public DbSet<Process> Processes { get; set; }
        public DbSet<ProcessStep> ProcessSteps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Workflow>()
                .HasMany(w => w.Steps)
                .WithOne(s => s.Workflow)
                .HasForeignKey(s => s.WorkflowId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Process>()
                .HasMany(p => p.Steps)
                .WithOne(s => s.Process)
                .HasForeignKey(s => s.ProcessId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProcessStep>()
                .HasOne(ps => ps.WorkflowStep)
                .WithMany()
                .HasForeignKey(ps => ps.WorkflowStepId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
