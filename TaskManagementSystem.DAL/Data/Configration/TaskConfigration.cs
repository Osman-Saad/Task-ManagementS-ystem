using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagementSystem.DAL.Models;
using Task =  TaskManagementSystem.DAL.Models.Task;
using TaskStatus =  TaskManagementSystem.DAL.Models.TaskStatus;

namespace TaskManagementSystem.DAL.Data.Configration
{
    public class TaskConfigration : IEntityTypeConfiguration<Task>
    {
        

       public void Configure(EntityTypeBuilder<Task> builder)
        {
            builder.Property(P => P.Title)
                .HasMaxLength(100).IsRequired();
            builder.Property(P => P.Description)
                .HasMaxLength(500).IsRequired();
            builder.Property(P => P.Status)
                .HasConversion(Status => Status.ToString(), Status => (TaskStatus)Enum.Parse(typeof(TaskStatus), Status));
            builder.HasOne<AppUser>(P => P.User)
                .WithMany(U => U.Tasks)
                .HasForeignKey(P => P.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
