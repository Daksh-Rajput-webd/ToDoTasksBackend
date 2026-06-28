using AutoMapper;
using ToDoTasksBackend.DTOs;
using ToDoTasksBackend.Models;

namespace ToDoTasksBackend.Mappings
{
    public class TaskAutoMapperProfile : Profile
    {
        public TaskAutoMapperProfile()
        {
            CreateMap<AddTaskDTO, TaskItem>();
            CreateMap<RegisterDTO, User>()
                    .ForMember(dest => dest.PasswordHash,
                        opt => opt.Ignore())
                    .ForMember(dest => dest.PasswordSalt,
                        opt => opt.Ignore());
            CreateMap<LoginDTO, User>();
        }
    }
}
