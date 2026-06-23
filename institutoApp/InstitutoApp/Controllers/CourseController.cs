using institutoApp.Common.Exception;
using institutoApp.Common.Interfaces;
using institutoApp.Common.Response;
using institutoApp.DTOs.Course;
using institutoApp.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace institutoApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : Controller
    {
        private readonly IGenericService<CourseResponseeDTO, CourseCreateDTO, CourseUpdateDTO> _courseService;

        public CourseController(IGenericService<CourseResponseeDTO, CourseCreateDTO, CourseUpdateDTO> courseService) {
            _courseService = courseService;
        }//end CONSTRUCTOR


        [HttpGet("getAll")]
        public async Task<ActionResult> Index() {

            try {
                var courses = await _courseService.getAllAsync();
                return Ok(courses);
                
            } catch (NotExistException ex) {
                return NotFound(new Ressponse<object> {
                    Success = false,
                    Message = ex.Message,
                    Data = null
                });

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }

        }//end METHOD Index

        [HttpGet("getById/{id}")]
        public async Task<ActionResult> Details(int id) {
            
            try {  
                if (id <= 0)
                    return BadRequest("The id must be greater than zero");
                
                var course = await _courseService.getByIdAsync(id);
                return Ok(course);

            } catch (InvalidFormatException ex) {
                return BadRequest(ex.Message);

            } catch (NotExistException ex) {
                return NotFound(ex.Message);

            } catch (Exception ex) {

                return BadRequest(ex.Message);
            }

        }//end METHOD Details

        
        [HttpPost("create")]
        public async Task<ActionResult> Create([FromBody] CourseCreateDTO createDTO) {
            
            try {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdCourse = await _courseService.CreateAsync(createDTO);
                return Created("Course create: ", createdCourse);

            } catch (ArgumentExceptionNull ex) {
                return BadRequest(ex.Message);

            } catch (DuplicateException ex) {
                return Conflict(ex.Message);

            } catch (CapacityExceededException ex) {
                return BadRequest(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }

        }//end METHOD Create

        [HttpPut("update")]
        public async Task<ActionResult> Edit([FromBody] CourseUpdateDTO createDTO) {
            
            try {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var updatedCourse = await _courseService.UpdateAsync(createDTO);
                return Ok(updatedCourse);

            } catch (ArgumentExceptionNull ex) {
                return BadRequest(ex.Message);

            } catch (DuplicateException ex) {
                return Conflict(ex.Message);

            } catch (NotExistException ex) {
                return NotFound(ex.Message);
            
            } catch (CapacityExceededException ex) {
                return BadRequest(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }

        }//end METHOD Edit

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> Delete(int id) {
            
            try {
                if (id <= 0)
                    return BadRequest("The id must be greater than zero");

                var deletedCourse = await _courseService.DeleteAsync(id);
                return Ok(deletedCourse);
            
            } catch (InvalidFormatException ex) {
                return BadRequest(ex.Message);

            } catch (NotExistException ex) {
                return NotFound(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }

        }//end METHOD Delete

        private Ressponse<object> ErrorResponse(string message) {
            
            return new Ressponse<object> {
                Success = false,
                Message = message,
                Data = null
            };
        }//end METHOD ErrorResponse


    }//end CLASS

}//end NAMESPACE
