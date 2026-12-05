
using System.Net.Http.Json;
using System.Text.Json;
using DiscussionForum.Data;

namespace DiscussionForum.Services
{
    public class CourseService
    {
        private readonly HttpClient _httpClient;

        public CourseService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<CourseInfo>> GetCoursesAsync()
        {
            var response = await _httpClient.GetAsync(
                "/02-courses/api/courses");

            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<CoursesApiResponse>(
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

            return result?.Courses?.Select(course => new CourseInfo
            {
                CourseId = course.Id,
                CourseCode = course.Code,
                CourseName = course.Title
            }).ToList() ?? new List<CourseInfo>();
        }

        private class CoursesApiResponse
        {
            public List<CourseApiItem> Courses { get; set; }
        }

        private class CourseApiItem
        {
            public string Id { get; set; }
            public string Code { get; set; }
            public string Title { get; set; }
        }
    }
}
