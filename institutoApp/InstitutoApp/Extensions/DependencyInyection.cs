using institutoApp.Common.Interfaces;
using institutoApp.Data;
using institutoApp.DTOs.Course;
using institutoApp.DTOs.Enrollment;
using institutoApp.DTOs.Student;
using institutoApp.Entities;
using institutoApp.Repository;
using institutoApp.Service;
using institutoApp.Service.Mapping;
using Microsoft.EntityFrameworkCore;

namespace institutoApp.Extensions
{
    public static class DependencyInyection {

        public static IServiceCollection addAplicationServices(
            this IServiceCollection services, IConfiguration configuration) {

            services.AddDbContext<ApplicationDBContext>(options => {

                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

            });

            //automapper
            services.AddAutoMapper(fg => { }, typeof(MappingProfile));

            //injection of dependency of repositories
            services.AddScoped<IGenericRepository<Student>, StudentRepository>();
            services.AddScoped<IGenericRepository<Enrollment>, EnrollmentRepository>();
            services.AddScoped<IGenericRepository<Course>, CourseRepository>();

            //injection of dependency of services
            services.AddScoped<IGenericService<StudentResponseDTO, StudentCreateDTO, StudentUpdateDTO>, StudentService>();
            services.AddScoped<IGenericService<CourseResponseeDTO, CourseCreateDTO, CourseUpdateDTO>, CourseService>();
            services.AddScoped<IGenericService<EnrollmentResponseDTO, EnrollmentCreateDTO, EnrollmentUpdateDTO>, EnrollmentService>();

            return services;

        } //end METHOD addApplicationServices


    }//end CLASS

}//end NAMESPACE
