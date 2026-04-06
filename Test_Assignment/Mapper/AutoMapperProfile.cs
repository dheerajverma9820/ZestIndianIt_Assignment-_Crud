using AutoMapper;
using Test_Assignment.Model.Entities;
using Test_Assignment.Model.RequestModel;
using Test_Assignment.Model.ResponseModel;

namespace Test_Assignment.Mapper;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<StudentRequestModel, Student>();
        CreateMap<UpdateStudentRequest, Student>();
        CreateMap<Student, StudentResponse>();
    }
}
