using Microsoft.AspNetCore.Mvc;

namespace Action_result.Controllers
{
    public class StudentController1 : Controller
    {
        [Route("Details/{id}")]
        public IActionResult Input(int id, string name)
        {
            string message = $"Student ID: {id}, Student Name: {name}";
            return Content(message);
        }
    }
}
