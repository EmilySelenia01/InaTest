using institutoApp.Common.Interfaces;
using institutoApp.Data;
using institutoApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Repository
{
    public class CourseRepository : IGenericRepository<Course> {

        private readonly ApplicationDBContext _context;

        public CourseRepository(ApplicationDBContext context) {
            _context = context;
        }//end CONSTRUCTOR

        //Using a lambda expression to retrieve only active courses from the database.
        public async Task<List<Course>> getAllAsync() {
            
            try {
                var courses = await _context.Courses.AsNoTracking().Where(c => c.Status == true).ToListAsync();
                return courses;
            
            } catch (Exception ex) {
                throw new Exception("Error in obtaining the courses: " + ex.Message);
            }

        }//end METHOD getAllAsync

        public async Task<Course> getByIdAsync(int id) {
            
            try {
                var course = await _context.Courses.AsNoTracking().Where(c => c.IdCourse == id && c.Status == true).FirstOrDefaultAsync();
                return course;

            } catch (Exception ex) {
                throw new Exception("Error in obtaining the courses: " + ex.Message);
            }

        }//end METHOD getByIdAsync

        public async Task<Course> CreateAsync(Course courseCreate) {
            
            try {
                _context.Courses.AddAsync(courseCreate);
                await _context.SaveChangesAsync();
                return courseCreate;

            } catch (Exception ex) {
                throw new Exception("Error in obtaining the courses: " + ex.Message);
            }

        }//end METHOD createAsync

        public async Task<Course> UpdateAsync(Course courseUpdate) {
            
            try {
                _context.Courses.Update(courseUpdate);
                await _context.SaveChangesAsync();
                return courseUpdate;

            } catch (Exception ex) {
                throw new Exception("Error in obtaining the courses: " + ex.Message);
            }

        }//end METHOD updateAsync

        public async Task<bool> DeleteAsync(int id) {
            
            try {
                var exist = await getByIdAsync(id);
                if (exist == null)
                    throw new Exception("The course does not exist");
                
                exist.Status = false;
                _context.Courses.Update(exist);
                await _context.SaveChangesAsync();
                return true;

            } catch (Exception ex) {
                throw new Exception("Error in obtaining the courses: " + ex.Message);
            }

        }//end METHOD deleteAsync


    }//end CLASS

}//end NAMESPACE

