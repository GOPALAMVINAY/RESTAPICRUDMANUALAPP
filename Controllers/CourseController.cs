using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RESTAPICRUDMANUALAPP.Models;

namespace RESTAPICRUDMANUALAPP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly CqrsContext _context;
        public CourseController(CqrsContext context)
        {
            _context = context;
        }
        //get list of courses
        [HttpGet]
        [Route("GetAllCourses")]
        public ActionResult GeAllCourses()
        { 
            return Ok(_context.Coursemasters.ToList());
        }
        //get specific course
        [HttpGet]
        [Route("GetCourse")]
        public ActionResult GetCourse(int id)
        {
            var course = _context.Coursemasters.Find(id);
            return Ok(course);
        }
        //add course
        [HttpPost]
        [Route("AddCourse")]
        public ActionResult AddCourse(Coursemaster coursemaster)
        {
            _context.Coursemasters.Add(coursemaster);
            _context.SaveChanges();
            return Ok("course Added Successfully");
        }
        //updatecourse
        [HttpPut]
        [Route("UpdateCourse")]
        public ActionResult UpdateCourse(int id,Coursemaster coursemaster)
        {
            _context.Coursemasters.Update(coursemaster);
            _context.SaveChanges();
            return Ok("course updated sucessfully");
        }
        //delete course
        [HttpDelete]
        [Route("Deletecourse")]
        public ActionResult Deletecourse(int id)
        {
            var courses = _context.Coursemasters.Find(id);
            if (courses == null)
            {
                return NotFound("course not found");
            }
            else
            {
                _context.Coursemasters.Remove(courses);
                _context.SaveChanges();

            }
            return Ok(courses);
        }

    }
}
