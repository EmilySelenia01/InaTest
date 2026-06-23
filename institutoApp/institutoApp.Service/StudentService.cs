using AutoMapper;
using institutoApp.Common.Exception;
using institutoApp.Common.Interfaces;
using institutoApp.Common.Response;
using institutoApp.DTOs.Student;
using institutoApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Mail;
using System.Text;

namespace institutoApp.Service
{

    public class StudentService : IGenericService<StudentResponseDTO, StudentCreateDTO, StudentUpdateDTO> {

        private readonly IGenericRepository<Student> _studentRepository;
        private readonly IMapper _mapping;

        public StudentService(IGenericRepository<Student> studentRepository, IMapper mapping) {
            _studentRepository = studentRepository;
            _mapping = mapping;
        }//end CONSTRUCTOR

        public async Task<Ressponse<List<StudentResponseDTO>>> getAllAsync() {

            var searchStudent = await _studentRepository.getAllAsync();
            if (searchStudent == null || !searchStudent.Any())
                throw new NotExistException("No students found in the database");

            return new Ressponse<List<StudentResponseDTO>> {
                Data = _mapping.Map<List<StudentResponseDTO>>(searchStudent),
                Success = true,
                Message = "Students obtained successfully"
            };

        }//end METHOD getAllAsync


        public async Task<Ressponse<StudentResponseDTO>> getByIdAsync(int id) {

            if (id <= 0)
                throw new ArgumentExceptionNull("The id cannot be zero");

            var existStudent = await _studentRepository.getByIdAsync(id);
            if (existStudent is null)
                throw new NotExistException($"No student found with id: {id}");

            return new Ressponse<StudentResponseDTO> {
                Data = _mapping.Map<StudentResponseDTO>(existStudent),
                Success = true,
                Message = "Student obtained successfully"
            };

        }//end METHOD getByIdAsync

        public async Task<Ressponse<StudentResponseDTO>> CreateAsync(StudentCreateDTO studentCreate) {
            if (studentCreate == null)
                throw new ArgumentExceptionNull("The student data cannot be null");

            //method private to validate duplicates
            await ValidateStudentDuplicatesAsync(studentCreate.Identification, studentCreate.Email);

            var student = _mapping.Map<Student>(studentCreate);
            student = await _studentRepository.CreateAsync(student);

            return new Ressponse<StudentResponseDTO> {
                Data = _mapping.Map<StudentResponseDTO>(student),
                Success = true,
                Message = "Student created successfully"
            };

        }//end METHOD CreateAsync

        public async Task<Ressponse<StudentResponseDTO>> UpdateAsync(StudentUpdateDTO studentUpdate) {
            
            var existStudent = await _studentRepository.getByIdAsync(studentUpdate.IdStudent);
            var studentDuplicate = await _studentRepository.getAllAsync();

            if (studentUpdate == null)
                throw new ArgumentExceptionNull("The student data cannot be null");

            if (existStudent is null)
                throw new NotExistException($"No student found with id: {studentUpdate.IdStudent}");

            //method private to validate duplicates
            await ValidateStudentDuplicatesAsync(studentUpdate.Identification, studentUpdate.Email, studentUpdate.IdStudent);

            var student = _mapping.Map<Student>(studentUpdate);
            student = await _studentRepository.UpdateAsync(student);

            return new Ressponse<StudentResponseDTO> {
                Data = _mapping.Map<StudentResponseDTO>(student),
                Success = true,
                Message = "Student updated successfully"
            };

        }//end METHOD UpdateAsync

        public async Task<Ressponse<bool>> DeleteAsync(int id) {
           
            var existStudent = await _studentRepository.getByIdAsync(id);
            if (existStudent is null)
                throw new NotExistException($"No student found with id: {id}");

            var deleteStudent = await _studentRepository.DeleteAsync(id);

            return new Ressponse<bool> {
                Data = deleteStudent,
                Success = true,
                Message = "Student deleted successfully"
            };

        }//end METHOD DeleteAsync

        private async Task ValidateStudentDuplicatesAsync(string identification, string email, int? idStudent = null) {
            
            var students = await _studentRepository.getAllAsync();

            if (students.Any(s => s.Identification == identification &&
                (!idStudent.HasValue || s.IdStudent != idStudent)))
                throw new DuplicateException($"Another student already has this ID {identification} registered.");
            
            if (students.Any(s => s.Email == email && (!idStudent.HasValue || s.IdStudent != idStudent)))
                throw new DuplicateException($"Another student already has this email {email} registered.");

        }//end METHOD ValidateStudentDuplicatesAsync

    }//end CLASS

}//end NAMESPACE

