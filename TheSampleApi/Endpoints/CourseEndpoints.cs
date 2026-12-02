using TheSampleApi.Data;
namespace TheSampleApi.Endpoints;

public static class  CourseEndpoints
{
    public static void AddCourseEndpoints(this WebApplication app)
    {
        app.MapGet("/courses", async (CourseData data) =>
        {
            //var courses = await courseData.GetCoursesAsync();
            return data.Courses;
        });
    }
}