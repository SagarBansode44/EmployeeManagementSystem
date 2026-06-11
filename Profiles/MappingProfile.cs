using AutoMapper;
using EmployeeManagementSystem.DTOs;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile() {

            CreateMap<Employee, EmployeeDto>();
            CreateMap<EmployeeDto, Employee>();
        } 
    }
}
