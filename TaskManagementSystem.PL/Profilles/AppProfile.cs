using AutoMapper;
using TaskManagementSystem.PL.ViewModels;
using Task = TaskManagementSystem.DAL.Models.Task;
namespace TaskManagementSystem.PL.Profilles
{
    public class AppProfile:Profile
    {
        public AppProfile()
        {
            CreateMap<Task, TaskViewModel>()
                           .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<TaskViewModel, Task>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse<TaskStatus>(src.Status)));
        }
    }
}
