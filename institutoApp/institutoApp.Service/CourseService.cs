using AutoMapper;
using institutoApp.Common.Exception;
using institutoApp.Common.Interfaces;
using institutoApp.Common.Response;
using institutoApp.DTOs.Course;
using institutoApp.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Service
{
    public class CourseService : IGenericService<CourseResponseeDTO, CourseCreateDTO, CourseUpdateDTO>
    {

        private readonly IGenericRepository<Course> _courseRepository;
        private readonly IMapper _mapping;
        

        public CourseService(IGenericRepository<Course> courseRepository, IMapper mapping)
        {
            _courseRepository = courseRepository;
            _mapping = mapping;

        }//end CONSTRUCTOR 


        public async Task<Ressponse<List<CourseResponseeDTO>>> getAllAsync() {

            var searchCourse = await _courseRepository.getAllAsync();
            if (searchCourse == null || !searchCourse.Any())
                throw new NotExistException("No courses found in the database");

            return new Ressponse<List<CourseResponseeDTO>> {
                Data = _mapping.Map<List<CourseResponseeDTO>>(searchCourse),
                Success = true,
                Message = "Courses obtained successfully"
            };

        }//end METHOD 

        public async Task<Ressponse<CourseResponseeDTO>> getByIdAsync(int id) {
            
            var existCourse = await _courseRepository.getByIdAsync(id);
            if (existCourse is null)
                throw new NotExistException($"No course found with id: {id}");

            return new Ressponse<CourseResponseeDTO> {
                Data = _mapping.Map<CourseResponseeDTO>(existCourse),
                Success = true,
                Message = "Course obtained successfully"
            };

        }//end METHOD getByIdAsync


        public async Task<Ressponse<CourseResponseeDTO>> CreateAsync(CourseCreateDTO entity) {
            
            if (entity == null)
                throw new ArgumentExceptionNull("The course data cannot be null");

            await ValidateCourseAsync(entity.Name, entity.MaximumCapacity);

            var course = _mapping.Map<Course>(entity);
            course = await _courseRepository.CreateAsync(course);

            return new Ressponse<CourseResponseeDTO> {
                Data = _mapping.Map<CourseResponseeDTO>(course),
                Success = true,
                Message = "Course created successfully"
            };

        }//end METHOD CreateAsync


        public async Task<Ressponse<CourseResponseeDTO>> UpdateAsync(CourseUpdateDTO entity) {

            if (entity == null)
                throw new ArgumentExceptionNull("The course data cannot be null");

            var existCourse = await _courseRepository.getByIdAsync(entity.IdCourse);
            if (existCourse is null)
                throw new NotExistException($"No course found with id: {entity.IdCourse}");

            //method private to validate duplicates
            await ValidateCourseAsync(entity.Name, entity.MaximumCapacity,entity.IdCourse);

            var course = _mapping.Map<Course>(entity);
            course = await _courseRepository.UpdateAsync(course);

            return new Ressponse<CourseResponseeDTO> {
                Data = _mapping.Map<CourseResponseeDTO>(course),
                Success = true,
                Message = "Course updated successfully"
            };

        }//end METHOD UpdateAsync

        public async Task<Ressponse<bool>> DeleteAsync(int id) {

            if (id <= 0)
                throw new InvalidFormatException("The course ID must be greater than zero");

            var existCourse = await _courseRepository.getByIdAsync(id);
            if (existCourse is null)
                throw new NotExistException($"No course found with id: {id}");

            var deleteCourse = await _courseRepository.DeleteAsync(id);

            return new Ressponse<bool> {
                Data = deleteCourse,
                Success = true,
                Message = "Course deleted successfully"
            };

        }//end METHOD DeleteAsync

        private async Task ValidateCourseAsync(string name, int maximumCapacity, int? idCourse = null) {

            var courses = await _courseRepository.getAllAsync();

            if (courses.Any(c => c.Name.ToLower() == name.ToLower() &&(!idCourse.HasValue || c.IdCourse != idCourse)))
                throw new DuplicateException($"A course with the name '{name}' already exists");
           
            if (maximumCapacity <= 0)
                throw new CapacityExceededException("The maximum capacity must be greater than zero");

        }//end METHOD ValidateCourseAsync

    }//end CLASS

}//end NAMESPACE

