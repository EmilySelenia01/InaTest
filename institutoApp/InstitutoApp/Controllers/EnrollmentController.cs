using institutoApp.Common.Exception;
using institutoApp.Common.Interfaces;
using institutoApp.DTOs.Course;
using institutoApp.DTOs.Enrollment;
using institutoApp.DTOs.Student;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace institutoApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentController : Controller
    {
        private readonly IGenericService<EnrollmentResponseDTO, EnrollmentCreateDTO, EnrollmentUpdateDTO> _enrollmentService;

        public EnrollmentController(IGenericService<EnrollmentResponseDTO, EnrollmentCreateDTO, EnrollmentUpdateDTO> enrollmentService) {
            _enrollmentService = enrollmentService;
        }//end CONSTRUCTOR


        [HttpGet("getAll")]
        public async Task<ActionResult> Index() {
            
            try {
                var enrollments = await _enrollmentService.getAllAsync();
                return Ok(enrollments);

            } catch (NotExistException ex) {
                return NotFound(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }
        }//end METHOD Index

        
        [HttpGet("getById/{id}")]
        public async Task<ActionResult> Details(int id) {

            try {
                var enrollment = await _enrollmentService.getByIdAsync(id);
                return Ok(enrollment);
            } catch (ArgumentExceptionNull ex) {
                return BadRequest(ex.Message);

            } catch (NotExistException ex) {
                return NotFound(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }
        }//end METHOD Details

        
        [HttpPost("create")]
        public async Task<ActionResult> Create([FromBody] EnrollmentCreateDTO createDTO) {

            try {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var createdEnrollment = await _enrollmentService.CreateAsync(createDTO);
                return Created("Enrollment create: ", createdEnrollment);

            } catch (ArgumentExceptionNull ex) {
                return BadRequest(ex.Message);

            } catch (DuplicateException ex) {
                return Conflict(ex.Message);

            } catch (NotExistException ex) {
                return Conflict(ex.Message);

            } catch (CapacityExceededException ex) {
                return Conflict(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }

        }//end METHOD Create

        
        [HttpPut("update")]
        public async Task<ActionResult> Edit([FromBody] EnrollmentUpdateDTO createDTO)
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }//end METHOD Edit


        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> Delete(int id) {
            
            try {
                if (id <= 0)
                    return BadRequest("The id must be greater than zero");

                var deletedEnrollment = await _enrollmentService.DeleteAsync(id);
                return Ok(deletedEnrollment);

            } catch (InvalidFormatException ex) {
                return BadRequest(ex.Message);

            } catch (NotExistException ex) {
                return NotFound(ex.Message);

            } catch (Exception ex) {
                return BadRequest(ex.Message);
            }

        }//end METHOD Delete


    }//end CLASS

}//end NAMESPACE
