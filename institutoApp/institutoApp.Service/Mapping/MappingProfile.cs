using AutoMapper;
using institutoApp.DTOs.Course;
using institutoApp.DTOs.Enrollment;
using institutoApp.DTOs.Student;
using institutoApp.Entities;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace institutoApp.Service.Mapping
{
    public class MappingProfile : Profile {


        public MappingProfile() {

            //create
            CreateMap<StudentCreateDTO, Student>();
            CreateMap<CourseCreateDTO, Course>();
            CreateMap<EnrollmentCreateDTO, Enrollment>();

            //update
            CreateMap<StudentUpdateDTO, Student>();
            CreateMap<CourseUpdateDTO, Course>();

            //response
            CreateMap<Student, StudentResponseDTO>();
            CreateMap<Course, CourseResponseeDTO>();
            //view the relationship between the entities
            CreateMap<Enrollment, EnrollmentResponseDTO>().ForMember(dest => dest.Student, opt => opt.MapFrom(src => src.Student))
                .ForMember(dest => dest.Course, opt => opt.MapFrom(src => src.Course));


        }//end CONSTRUCTOR


    }//end CLASS

}//end NAMESPACE

