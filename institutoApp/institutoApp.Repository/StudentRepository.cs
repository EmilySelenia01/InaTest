using institutoApp.Common.Interfaces;
using institutoApp.Data;
using institutoApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Repository
{
    public class StudentRepository : IGenericRepository<Student> {

        private readonly ApplicationDBContext _context;

        public StudentRepository(ApplicationDBContext context) {
            _context = context;
        }//end CONSTRUCTOR

        //Using a lambda expression to retrieve only active courses from the database.
        public async Task<List<Student>> getAllAsync() {

            try {
                var students = await _context.Students.AsNoTracking().Where(s => s.Status == true).ToListAsync();
                return students;

            } catch (Exception ex) {
                throw new Exception("Error in obtaining the students: " + ex.Message);
            }

        }//end METHOD getAllAsync

        public async Task<Student> getByIdAsync(int id) {
            
            try {
                var student = await _context.Students.AsNoTracking().Where(s => s.IdStudent == id && s.Status == true).FirstOrDefaultAsync();
                return student;

            } catch (Exception ex) {
                throw new Exception("Error in obtaining the student : " + ex.Message);
            }

        }//end METHOD getByIdAsync

        public async Task<Student> CreateAsync(Student studentCreate) {
            
            try {
                _context.Students.AddAsync(studentCreate);
                await _context.SaveChangesAsync();
                return studentCreate;

            } catch (Exception ex) {
                throw new Exception("Error in create the student: " + ex.Message);
            }

        }//end METHOD CreateAsync

        public async Task<Student> UpdateAsync(Student studentUpdate) {
            
            try {
                _context.Students.Update(studentUpdate);
                await _context.SaveChangesAsync();
                return studentUpdate;

            } catch (Exception ex) {
                throw new Exception("Error in update the student:" + ex.Message);
            }

        }//end METHOD UpdateAsync

        public async Task<bool> DeleteAsync(int id) {
            
            try {
                var exist = await getByIdAsync(id);
                if (exist == null)
                    throw new Exception("The student does not exist");
                
                exist.Status = false;
                _context.Students.Update(exist);
                await _context.SaveChangesAsync();
                return true;

            } catch (Exception ex) {
                throw new Exception("Error in delete the student: " + ex.Message);
            }

        }//end METHOD DeleteAsync


    }//end CLASS

}//end NAMESPACE
