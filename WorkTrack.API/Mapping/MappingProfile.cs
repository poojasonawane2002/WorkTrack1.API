using AutoMapper;
using WorkTrack.API.DTOs;
using WorkTrack.API.DTOs.Employee;
using WorkTrack.API.Models;

namespace WorkTrack.API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateEmployeeDto, Employee>();
            CreateMap<UpdateEmployeeDto, Employee>();
            CreateMap<Employee, EmployeeResponseDto>().ReverseMap();
        }
    }
}