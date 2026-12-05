
using DiscussionForum.Services;
using Microsoft.AspNetCore.Mvc;

namespace DiscussionForum.Controllers
{
    public class CoursesController : Controller
    {
        private readonly CourseService _courseService;

        public CoursesController(CourseService courseService)
        {
            _courseService = courseService;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseService.GetCoursesAsync();

            return View(courses);
        }
    }
}
