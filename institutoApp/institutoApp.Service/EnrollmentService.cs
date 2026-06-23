using AutoMapper;
using institutoApp.Common.Exception;
using institutoApp.Common.Interfaces;
using institutoApp.Common.Response;
using institutoApp.DTOs.Enrollment;
using institutoApp.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Service
{
    public class EnrollmentService : IGenericService<EnrollmentResponseDTO, EnrollmentCreateDTO, EnrollmentUpdateDTO>
    {
        private readonly IGenericRepository<Enrollment> _enrollmentRepository;
        private readonly IMapper _mapping;
        private readonly IGenericRepository<Course> _courseRepository;
        private readonly IGenericRepository<Student> _studentRepository;

        public EnrollmentService(IGenericRepository<Enrollment> enrollmentRepository, IMapper mapping, 
            IGenericRepository<Course> courseRepository, IGenericRepository<Student> studentRepository ) {
            _enrollmentRepository = enrollmentRepository;
            _mapping = mapping;
            _courseRepository = courseRepository;
            _studentRepository = studentRepository;

        }//end CONSTRUCTOR

        public async Task<Ressponse<List<EnrollmentResponseDTO>>> getAllAsync() {
            
            var searchEnrollment = await _enrollmentRepository.getAllAsync();
            if (searchEnrollment == null || !searchEnrollment.Any())
                throw new NotExistException("No enrollments found in the database");

            return new Ressponse<List<EnrollmentResponseDTO>> {
                Data = _mapping.Map<List<EnrollmentResponseDTO>>(searchEnrollment),
                Success = true,
                Message = "Enrollments obtained successfully"
            };

        }//end METHOD getAllAsync

        public async Task<Ressponse<EnrollmentResponseDTO>> getByIdAsync(int id) {
            if (id <= 0)
                throw new ArgumentExceptionNull("The enrollment id must be greater than zero");

            var existEnrollment = await _enrollmentRepository.getByIdAsync(id);
            if (existEnrollment is null)
                throw new NotExistException($"No enrollment found with id: {id}");

            return new Ressponse<EnrollmentResponseDTO> {
                Data = _mapping.Map<EnrollmentResponseDTO>(existEnrollment),
                Success = true,
                Message = "Enrollment obtained successfully"
            };

        }//end METHOD getByIdAsync

        public async Task<Ressponse<EnrollmentResponseDTO>> CreateAsync(EnrollmentCreateDTO enrollmentCreate) {
            
            if (enrollmentCreate == null)
                throw new ArgumentExceptionNull("The enrollment data cannot be null");

            var existEnrollment = await _enrollmentRepository.getAllAsync();
            if (existEnrollment.Any(e => e.IdStudent == enrollmentCreate.IdStudent && e.IdCourse == enrollmentCreate.IdCourse))
                throw new DuplicateException($"The student with id '{enrollmentCreate.IdStudent}' is already enrolled in the course with id '{enrollmentCreate.IdCourse}'");

            // Check if the course exists
            var course = await _courseRepository.getByIdAsync(enrollmentCreate.IdCourse);
            if (course is null)
                throw new NotExistException($"No course found with id: {enrollmentCreate.IdCourse}");

            var enrolledCount = existEnrollment.Count(e =>e.IdCourse == enrollmentCreate.IdCourse);
            if (enrolledCount >= course.MaximumCapacity)
                throw new CapacityExceededException($"The course with id '{enrollmentCreate.IdCourse}' has reached its maximum capacity");

            // Check if the student exists
            var student = await _studentRepository.getByIdAsync(enrollmentCreate.IdStudent);
            if (student is null)
                throw new NotExistException($"No student found with id: {enrollmentCreate.IdStudent}");

            var enrollment = _mapping.Map<Enrollment>(enrollmentCreate);
            enrollment = await _enrollmentRepository.CreateAsync(enrollment);

            return new Ressponse<EnrollmentResponseDTO> {
                Data = _mapping.Map<EnrollmentResponseDTO>(enrollment),
                Success = true,
                Message = "Enrollment created successfully"
            };

        }//end METHOD CreateAsync

        public async Task<Ressponse<bool>> DeleteAsync(int id) {

            if (id <= 0)
                throw new InvalidFormatException("The enrollment id must be greater than zero");

            var existEnrollment = await _enrollmentRepository.getByIdAsync(id);
            if (existEnrollment is null)
                throw new NotExistException($"No enrollment found with id: {id}");

            return new Ressponse<bool> {
                Data = await _enrollmentRepository.DeleteAsync(id),
                Success = true,
                Message = "Enrollment deleted successfully"
            };

        }//end METHOD 

        public async Task<Ressponse<EnrollmentResponseDTO>> UpdateAsync(EnrollmentUpdateDTO entity)
        {
            throw new NotImplementedException();
        }
    }//end CLASS

}//end NAMESPACE

