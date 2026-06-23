using institutoApp.Common.Exception;
using institutoApp.Common.Interfaces;
using institutoApp.DTOs.Course;
using institutoApp.DTOs.Student;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace institutoApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : Controller
    {

        private readonly IGenericService<StudentResponseDTO, StudentCreateDTO, StudentUpdateDTO> _studentService;

        public StudentController(IGenericService<StudentResponseDTO, StudentCreateDTO, StudentUpdateDTO> studentService) {
            _studentService = studentService;
        }//end CONSTRUCTOR


        [HttpGet("getAll")]
        public async Task<ActionResult> Index() {

            try {
                var students = await _studentService.getAllAsync();
                return Ok(students);
               
            } catch (NotExistException ex) {
                return NotFound(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }

        }//end METHOD Index

        [HttpGet("getById/{id}")]
        public async Task<ActionResult> Details(int id) {

            try {
                var student = await _studentService.getByIdAsync(id);
                return Ok(student);

            } catch (ArgumentExceptionNull ex) {
                return BadRequest(ex.Message); 

            } catch (NotExistException ex) {
                return NotFound(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            } 

        }//end METHOD Details

        [HttpPost("create")]
        public async Task<ActionResult> Create([FromBody] StudentCreateDTO createDTO) {
            
            try {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var createdStudent = await _studentService.CreateAsync(createDTO);
                return Created("Student create: ",createdStudent);

            } catch (ArgumentExceptionNull ex) {
                return BadRequest(ex.Message);

            } catch (InvalidFormatException ex) {
                return BadRequest(ex.Message);

            } catch (DuplicateException ex) {
                return Conflict(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }

        }//end METHOD Create

        [HttpPut("update")]
        public async Task<ActionResult> Edit([FromBody] StudentUpdateDTO updateDTO) {
           
            try {
                if (!ModelState.IsValid)
                     return BadRequest(ModelState);
                var updatedStudent = await _studentService.UpdateAsync(updateDTO);
                return Ok(updatedStudent);

            } catch (ArgumentExceptionNull ex) {
                return BadRequest(ex.Message);

            } catch (NotExistException ex) {
                return NotFound(ex.Message);

            } catch (InvalidFormatException ex) {
                return BadRequest(ex.Message);

            } catch (DuplicateException ex) {
                return Conflict(ex.Message);

            } catch (Exception ex){
                return BadRequest(ex.Message);
            }

        }//end METHOD Edit


        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> Delete(int id) {
            
            try {
                if (id <= 0)
                    return BadRequest("The id must be greater than zero");
                var deletedStudent = await _studentService.DeleteAsync(id);
                return Ok(deletedStudent);

            } catch (NotExistException ex) {
                return NotFound(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }

        }//end METHOD Delete


    }//end CLASS

}//end NAMESPACE
