using institutoApp.Common.Interfaces;
using institutoApp.Data;
using institutoApp.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace institutoApp.Repository
{
    public class EnrollmentRepository : IGenericRepository<Enrollment> {

        private readonly ApplicationDBContext _context;

        public EnrollmentRepository(ApplicationDBContext context) {
            _context = context;
        }//end CONSTRUCTOR

        //Using a lambda expression to retrieve only active courses from the database.
        public async Task<List<Enrollment>> getAllAsync() {
            
            try {
                var enrollments = await _context.Enrollments.AsNoTracking().
                    Include(e => e.Student).Include(e => e.Course).
                    Where(p => p.Status== true).ToListAsync();
                return enrollments;

            } catch (Exception ex) {
                throw new Exception("Error in obtaining the enrollments: " + ex.Message);
            }

        }//end METHOD getAllAsync

        public async Task<Enrollment> getByIdAsync(int id) {
            
            try {
                var enrollment = await _context.Enrollments.AsNoTracking().
                    Include(e => e.Student).Include(e => e.Course).
                    Where(p => p.Id == id && p.Status == true).FirstOrDefaultAsync();
                return enrollment;

            } catch (Exception ex) {
                throw new Exception("Error in obtaining the enrollment: " + ex.Message);
            }

        }//end METHOD getByIdAsync

        public async Task<Enrollment> CreateAsync(Enrollment enrollmentCreate) {
            
            try {
                await _context.Enrollments.AddAsync(enrollmentCreate);
                await _context.SaveChangesAsync();

                var enrollment = await _context.Enrollments.AsNoTracking().
                    Include(e => e.Student).Include(e => e.Course).
                    FirstOrDefaultAsync(p => p.Id == enrollmentCreate.Id && p.Status == true);

                return enrollment;
            
            } catch (Exception ex) {
                throw new Exception("Error in creating the enrollments: " + ex.Message);
            }

        }//end METHOD createAsync

        public async Task<Enrollment> UpdateAsync(Enrollment enrollmentUpdate) {
            
            try {
                _context.Enrollments.Update(enrollmentUpdate);
                await _context.SaveChangesAsync();
                
                var enrollment = await _context.Enrollments.AsNoTracking().
                    Include(e => e.Student).Include(e => e.Course).
                    FirstOrDefaultAsync(p => p.Id == enrollmentUpdate.Id && p.Status == true);

                return enrollment;

            } catch (Exception ex) {
                throw new Exception("Error in updating the enrollments: " + ex.Message);
            }

        }//end METHOD updateAsync

        public async Task<bool> DeleteAsync(int id) {
            
            try {

                var exist = await getByIdAsync(id);
                if (exist != null) {
                    
                    exist.Status = false;
                    _context.Enrollments.Update(exist);
                    await _context.SaveChangesAsync();
                    return true;

                } else
                    throw new Exception("The enrollment does not exist");
                
            } catch (Exception ex) {
                throw new Exception("Error in delete the enrollment: " + ex.Message);
            }

        }//end METHOD deleteAsync



    }//end CLASS

}//end NAMESPACE

