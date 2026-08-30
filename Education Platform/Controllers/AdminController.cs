using Education_Platform.Entity.Admin;
using Education_Platform.Entity.ContactUs;
using Education_Platform.Entity.Courses;
using Education_Platform.Entity.Shared;
using Education_Platform.Entity.Student;
using Education_Platform.Entity.Teacher;
using Education_Platform.Pagnations;
using Education_Platform.Services;
using Education_Platform.Services.IServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace Education_Platform.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = DefaultRoles.Admin)]
//[Authorize(Roles = DefaultRoles.Admin, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

public class AdminController(
    IAdminServices adminServices,
    IContactUsServices contactUsServices,
    ITeacherServices teacherServices,
    ISchool_ClassServices school_ClassServices,
    IPlanServices planServices,
    ICourseServices courseServices) : ControllerBase
{
    private readonly IAdminServices adminServices = adminServices;
    private readonly IContactUsServices contactUsServices = contactUsServices;
    private readonly ITeacherServices teacherServices = teacherServices;
    private readonly ISchool_ClassServices school_ClassServices = school_ClassServices;
    private readonly IPlanServices planServices = planServices;
    private readonly ICourseServices courseServices = courseServices;

    [HttpPost("create-Admin")]
    public async Task<IActionResult> CreateAdminAsync([FromBody] CreateAdmin request, CancellationToken cancellationToken = default)
    {
        Response.Headers.Add("Access-Control-Allow-Origin", "*");
        var result = await adminServices.CreateAdminAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();

    }
    [HttpGet("Admin-info/{id}")]
    public async Task<IActionResult> GetAdminAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAdminAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-Admin")]
    public async Task<IActionResult> UpdateAdminAsync([FromBody] UpdateAdmin request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateAdminAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-Admin/{id}")]
    public async Task<IActionResult> DeleteAdminAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteAdminAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-academic-year")]
    public async Task<IActionResult> CreateAcademicYearAsync([FromBody] CreateAcademicYear request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateAcademicYearAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // DeleteAcademicYearAsync
    [HttpDelete("delete-academic-year/{id}")]
    public async Task<IActionResult> DeleteAcademicYearAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteAcademicYearAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-plan")]
    public async Task<IActionResult> CreatePlanAsync([FromBody] CreatePlan createPlan, CancellationToken cancellationToken = default)
    {
        var result = await planServices.CreatePlanAsync(createPlan, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-plan/{id}")]
    public async Task<IActionResult> DeletePlanAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await planServices.DeletePlanAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-plan")]
    public async Task<IActionResult> UpdatePlanAsync([FromBody] All_Plans request, CancellationToken cancellationToken = default)
    {
        var result = await planServices.UpdatePlanAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-stage")]
    public async Task<IActionResult> CreateStageAsync([FromBody] CreateStage request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateStageAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-stage/{id}")]
    public async Task<IActionResult> DeleteStageAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteStageAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpDelete("delete-study-level/{id}")]
    public async Task<IActionResult> DeleteStudyLevelAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteStudyLevelAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-study-level")]
    public async Task<IActionResult> CreateStudyLevelAsync([FromBody] CreateStudyLevel request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateStudyLevelAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use UpdateStudyLevelAsync
    [HttpPut("update-study-level")]
    public async Task<IActionResult> UpdateStudyLevelAsync([FromBody] UpdateStudyLevel request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateStudyLevelAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-plan-levels")]
    public async Task<IActionResult> CreatePlanLevelsAsync([FromBody] CreatePlan_Levels request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreatePlan_LevelsAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-plan-levels")]
    public async Task<IActionResult> UpdatePlanLevelsAsync([FromBody] UpdatePlan_Levels request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdatePlan_LevelsAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use DeletePlanLevelAsync

    [HttpDelete("delete-plan-level/{planId}/{studyLevelId}")]
    public async Task<IActionResult> DeletePlanLevelAsync(int planId, int studyLevelId, CancellationToken cancellationToken = default)
    {
        var result = await planServices.DeletePlanLevelAsync(planId, studyLevelId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-school-class")]
    public async Task<IActionResult> CreateSchoolClassAsync([FromBody] CreateSchoolClass request, CancellationToken cancellationToken = default)
    {
        var result = await school_ClassServices.CreateSchoolClassAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-school-class")]
    public async Task<IActionResult> UpdateSchoolClassAsync([FromBody] UpdateSchoolClass request, CancellationToken cancellationToken = default)
    {
        var result = await school_ClassServices.UpdateSchoolClassAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-school-class/{id}")]
    public async Task<IActionResult> DeleteSchoolClassAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await school_ClassServices.DeleteSchoolClassAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-course")]
    public async Task<IActionResult> CreateCourseAsync([FromBody] CreateCourse request, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.CreateCourseAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetCourseForUpdateAsync
    [HttpGet("CourseInfo-for-update/{id}")]
    public async Task<IActionResult> GetCourseForUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCourseForUpdateAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPut("update-course")]
    public async Task<IActionResult> UpdateCourseAsync([FromBody] UpdateCourse request, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.UpdateCourseAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("add-course-to-plan/{courseId}/{planId}")]
    public async Task<IActionResult> AddCourseToPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.AddCourseToPlanAsync(courseId, planId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-course-from-plan/{courseId}/{planId}")]
    public async Task<IActionResult> DeleteCourseFromPlanAsync(int courseId, int planId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.DeleteCourseFromPlanAsync(courseId, planId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-course/{id}")]
    public async Task<IActionResult> DeleteCourseAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.DeleteCourseAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    //[HttpPost("add-course-to-academic-year/{courseId}/{academicYearId}")]
    //public async Task<IActionResult> AddCourseToAcademicYearAsync(int courseId, int academicYearId, CancellationToken cancellationToken = default)
    //{
    //    var result = await courseServices.AddCourseToAcademicYearAsync(courseId, academicYearId, cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}
    //[HttpPost("add-teacher-to-study-level/{teacherId}/{studyLevelId}")]
    //public async Task<IActionResult> AddTeacherToStudyLevelAsync(int teacherId, int studyLevelId, CancellationToken cancellationToken = default)
    //{
    //    var result = await adminServices.AddTeacherToStudyLevelAsync(teacherId, studyLevelId, cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}
    // [HttpDelete("remove-teacher-from-study-level/{teacherId}/{studyLevelId}")]
    // public async Task<IActionResult> RemoveTeacherFromStudyLevelAsync(int teacherId, int studyLevelId, CancellationToken cancellationToken = default)
    //[HttpPost("add-teacher-to-semester/{teacherId}/{semesterId}")]
    //public async Task<IActionResult> AddTeacherToSemesterAsync(int teacherId, int semesterId, CancellationToken cancellationToken = default)
    //{
    //    var result = await adminServices.AddTeacherToSemesterAsync(teacherId, semesterId, cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}
    [HttpPost("add-teacher-to-Course/{TeacherId:int}/{courseId:int}")]
    public async Task<IActionResult> AddTeacherToCourseAsync(int TeacherId, int courseId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AddTeacherToCourseAsync(TeacherId, courseId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use DeleteTeacherFromCourseAsync
    [HttpDelete("remove-teacher-from-course/{teacherId}/{courseId}")]
    public async Task<IActionResult> RemoveTeacherFromCourseAsync(int teacherId, int courseId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteTeacherFromCourseAsync(teacherId, courseId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("add-lec-to-schedule")]
    public async Task<IActionResult> AddLecToScheduleAsync([FromBody] AddScheduleLec request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AddLecToScheduleAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-lec-to-schedule")]
    public async Task<IActionResult> UpdateLecToScheduleAsync([FromBody] UpdateScheduleLec request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateLecToScheduleAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("Delete-lec-to-schedule/{id}")]
    public async Task<IActionResult> DeleteLecToScheduleAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteLecToScheduleAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-schedule")]
    public async Task<IActionResult> CreateScheduleAsync([FromBody] CreateSchedule request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateScheduleAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-schedule")]
    public async Task<IActionResult> UpdateScheduleAsync([FromBody] UpdateSchedule request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateScheduleAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use CreateScheduleDayAsync
    [HttpPost("create-schedule-day")]
    public async Task<IActionResult> CreateScheduleDayAsync([FromBody] CreateScheduleDay request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateScheduleDayAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use UpdateScheduleDayAsync
    [HttpPut("update-schedule-day")]
    public async Task<IActionResult> UpdateScheduleDayAsync([FromBody] UpdateScheduleDay request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateScheduleDayAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use DeleteScheduleDayAsync
    [HttpDelete("delete-schedule-day/{id}")]
    public async Task<IActionResult> DeleteScheduleDayAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteScheduleDayAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-schedule/{id}")]
    public async Task<IActionResult> DeleteScheduleAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteScheduleAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use StartLectureAsync
    [HttpPost("Add-Lecture-Link")]
    public async Task<IActionResult> AddLectureLinkAsync([FromForm] StartLec request, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.AddLectureLinkAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use DeleteLectureLinkAsync
    [HttpDelete("Delete-Lecture-Link/{lecId}")]
    public async Task<IActionResult> DeleteLectureLinkAsync(int lecId, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.DeleteLectureLinkAsync(lecId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-job-discount")]
    public async Task<IActionResult> CreateJobDiscountAsync([FromBody] CreateJobDiscount request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateJobDiscountAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-job-discount")]
    public async Task<IActionResult> UpdateJobDiscountAsync([FromBody] UpdateJobDiscount request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateJobDiscountAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-job-discount/{id}")]
    public async Task<IActionResult> DeleteJobDiscountAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteJobDiscountAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("create-discount-code")]
    public async Task<IActionResult> CreateDiscountCodeAsync([FromBody] CreateDiscountCode request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.CreateDiscountCodeAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-discount-code")]
    public async Task<IActionResult> UpdateDiscountCodeAsync([FromBody] UpdateDiscountCode request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateDiscountCodeAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("toggle-discount-code-status/{id}")]
    public async Task<IActionResult> ToggleDiscountCodeStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.ToggleDiscountCodeStatusAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-discount-code/{id}")]
    public async Task<IActionResult> DeleteDiscountCodeAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteDiscountCodeAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("add-student-to-school-class/{studentId}/{schoolClassId}")]
    public async Task<IActionResult> AddStudentToSchoolClassAsync(int studentId, int schoolClassId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AddStudentToSchoolClassAsync(studentId, schoolClassId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("remove-student-from-school-class/{studentId}")]
    public async Task<IActionResult> RemoveStudentFromSchoolClassAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.RemoveStudentFromSchoolClassAsync(studentId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("import-students-from-excel")]
    public async Task<IActionResult> ImportStudentsFromExcel(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Please upload a valid Excel file");

        var extension = Path.GetExtension(file.FileName).ToLower();
        if (extension != ".xlsx" && extension != ".xls")
            return BadRequest("Only Excel files (.xlsx, .xls) are allowed");


        var result = await adminServices.ImportStudentsFromExcel(file, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("download-sample")]
    public IActionResult DownloadSample()
    {
        using (var package = new ExcelPackage())
        {
            var worksheet = package.Workbook.Worksheets.Add("Students");

            // العناوين
            worksheet.Cells[1, 1].Value = "First Name";
            worksheet.Cells[1, 2].Value = "Second Name";
            worksheet.Cells[1, 3].Value = "Third Name"; // إضافة الاسم الثالث
            worksheet.Cells[1, 4].Value = "Country";
            worksheet.Cells[1, 5].Value = "Governorate";
            worksheet.Cells[1, 6].Value = "Birth Date (MM/dd/yyyy)";
            worksheet.Cells[1, 7].Value = "Gender";
            worksheet.Cells[1, 8].Value = "Phone Number";
            worksheet.Cells[1, 9].Value = "SSN";
            worksheet.Cells[1, 10].Value = "Email";
            worksheet.Cells[1, 11].Value = "Password";
            worksheet.Cells[1, 12].Value = "Stage ID"; // إضافة ID المرحلة
            worksheet.Cells[1, 13].Value = "Study Level ID"; // إضافة ID مستوى الدراسة
            worksheet.Cells[1, 14].Value = "Semester ID"; // إضافة ID الفصل الدراسي

            // بيانات الأمثلة
            var sampleData = new List<string[]>
        {
            new[] { "Ahmed", "Mohamed", "Ali", "Egypt", "Cairo", "07/15/2003", "male", "01001234567", "12345678901234", "ahmed@gmail.com", "P@ssw0rd123", "1", "1", "1" },
            new[] { "Sara", "Ali", "Hassan", "Egypt", "Alexandria", "03/22/2002", "female", "01111234567", "98765432109876", "sara@example.com", "Sara123$", "1", "1", "1" },
            new[] { "Mahmoud", "Samy", "Khaled", "Egypt", "Giza", "11/05/2001", "male", "01221234567", "45678901234567", "mahmoud@domain.com", "M@hmoud2023", "1", "1", "1" },
            new[] { "Mona", "Hany", "Mohamed", "Egypt", "Luxor", "09/30/2004", "female", "01551234567", "34567890123456", "mona.hany@mail.com", "Mon@789!", "1", "1", "1" }
        };

            for (int i = 0; i < sampleData.Count; i++)
            {
                for (int j = 0; j < sampleData[i].Length; j++)
                {
                    worksheet.Cells[i + 2, j + 1].Value = sampleData[i][j];
                }
            }

            // تنسيق رأس الجدول
            using (var range = worksheet.Cells[1, 1, 1, 14]) // تعديل النطاق إلى 14
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
            }

            var stream = new MemoryStream();
            package.SaveAs(stream);
            stream.Position = 0;

            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Students_Import_Sample.xlsx");
        }
    }


    [HttpPost("upload-student-files")]
    public async Task<IActionResult> UploadStudentFiles(List<IFormFile> files)
    {

        if (files == null || files.Count == 0)
            return BadRequest("Please upload at least one file");

        var result = await adminServices.UploadStudentFiles(files);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }


    [HttpGet("Get-UnSolved-UserProblem")]
    public async Task<IActionResult> GetContactUsAsync(CancellationToken cancellationToken = default)
    {
        var result = await contactUsServices.GetAllProblemsAsync(cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpGet("Get-Solved-UserProblem")]
    public async Task<IActionResult> GetSolvedUserProblemsAsync(CancellationToken cancellationToken = default)
    {
        var result = await contactUsServices.GetSolvedProblemsAsync(cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("Solve-UserProblem")]
    public async Task<IActionResult> SolveUserProblemAsync(UserProblemResponse response, CancellationToken cancellationToken = default)
    {
        var result = await contactUsServices.ResolveProblemAsync(response, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("Delete-UserProblem/{problemId}")]
    public async Task<IActionResult> DeleteUserProblemAsync(int problemId, CancellationToken cancellationToken = default)
    {
        var result = await contactUsServices.DeleteProblemByAdminAsync(problemId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // add AddTeacherToSchoolClassAsync
    [HttpPost("teacher-to-class/{teacherId:int}/{schoolClassId:int}/{courseId:int}")]
    public async Task<IActionResult> AddTeacherToSchoolClassAsync(int teacherId, int schoolClassId, int courseId, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.AddTeacherToSchoolClassAsync(teacherId, schoolClassId, courseId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }


    // GetAllStudentsAsync
    [HttpGet("All-Applications")]
    public async Task<IActionResult> GetAllApplicationsAsync([FromQuery] RequestFilters requestFilters, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAllStudentsApplicationsAsync(requestFilters, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("Rejection-Application/{studentId}")]
    public async Task<IActionResult> RejectionStudentApplicationAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.RejectionStudentApplicationAsync(studentId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // AcceptStudentApplicationAsync
    [HttpPut("Acceptance-Application/{studentId}")]
    public async Task<IActionResult> AcceptStudentApplication(int studentId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AcceptStudentApplicationAsync(studentId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetAllStudyLevelsWithSchoolClassesAsync
    [HttpGet("study-levels-with-classes/{studyLevelId:int}")]
    public async Task<IActionResult> GetAllStudyLevelsWithSchoolClassesAsync(int studyLevelId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAllStudyLevelsWithSchoolClassesAsync(studyLevelId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetSchoolClassDetailsAsync
    [HttpGet("school-class-details/{schoolClassId}")]
    public async Task<IActionResult> GetSchoolClassDetailsAsync(int schoolClassId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetSchoolClassDetailsAsync(schoolClassId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    // use GetAllParentJobDiscountRequestsAsync
    [HttpGet("parent-job-discount-requests")]
    public async Task<IActionResult> GetAllParentJobDiscountRequestsAsync([FromQuery] RequestFilters requestFilters, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAllParentJobDiscountRequestsAsync(requestFilters, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use AcceptParentJobDiscountRequestAsync
    [HttpPut("accept-parent-job-discount/{parentId}/{jobId}")]
    public async Task<IActionResult> AcceptParentJobDiscountRequestAsync(int parentId, int jobId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AcceptParentJobDiscountRequestAsync(parentId, jobId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use RejectParentJobDiscountRequestAsync
    [HttpDelete("reject-parent-job-discount/{parentId}")]
    public async Task<IActionResult> RejectParentJobDiscountRequestAsync(int parentId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.RejectParentJobDiscountRequestAsync(parentId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetAllJobDiscountsAsync
    [HttpGet("job-discounts")]
    public async Task<IActionResult> GetAllJobDiscountsAsync(CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAllJobDiscountsAsync(cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetAllDiscountCodesAsync
    [HttpGet("discount-codes")]
    public async Task<IActionResult> GetAllDiscountCodesAsync(CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAllDiscountCodesAsync(cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use DiscountCodeAsync
    [HttpPut("update-discount-code-status/{id}")]
    public async Task<IActionResult> UpdateDiscountCodeStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateDiscountCodeStatus(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetStudentsByStudyLevelsInOnlinPlanAsync
    [HttpGet("students-in-study-levels-in-online-plan")]
    public async Task<IActionResult> GetStudentsByStudyLevelsInOnlinPlanAsync(CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetStudentsByStudyLevelsInOnlinPlanAsync(cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetStudentsByStudyLevelsInOnlinCoursesAsync
    [HttpGet("students-in-study-levels-in-online-courses")]
    public async Task<IActionResult> GetStudentsByStudyLevelsInOnlinCoursesAsync(CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetStudentsByStudyLevelsInOnlinCoursesAsync(cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // Add Student to School Class in Online Plan
    [HttpPost("add-student-to-school-class-in-online-plan")]
    public async Task<IActionResult> AddStudentToSchoolClassInOnlinPlanAsync([FromBody] AddStudentToSchoolClass request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AddStudentToSchoolClassInOnlinPlanAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // Add Student to Teacher in Plan
    //[HttpPost("add-student-to-teacher-in-plan")]
    //public async Task<IActionResult> AddStudentToTeacherInPlanAsync([FromBody] AddStudentToTeacherRequest request, CancellationToken cancellationToken = default)
    //{
    //    var result = await adminServices.AddStudentToTeacherInPlanAsync(request, cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}
    // use GetPlanDetailsAsync
    [HttpGet("plan-details/{planId}")]
    public async Task<IActionResult> GetPlanDetailsAsync(int planId, CancellationToken cancellationToken = default)
    {
        var result = await planServices.GetPlanDetailsAsync(planId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetOnlinCoursesPlanLevelsAsync
    [HttpGet("Onlin-courses-plan-levels/{planId}")]
    public async Task<IActionResult> GetOnlinCoursesPlanLevelsAsync(int planId, CancellationToken cancellationToken = default)
    {
        var result = await planServices.GetOnlinCoursesPlanLevelsAsync(planId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetCoursesInStudyLevelAsync
    [HttpGet("courses-in-study-level/{planId:int}/{studyLevelId:int}")]
    public async Task<IActionResult> GetCoursesInStudyLevelAsync(int planId, int studyLevelId, CancellationToken cancellationToken = default)
    {
        var result = await planServices.GetCoursesInStudyLevelAsync(planId, studyLevelId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetAllPlansLevelsSemesters
    [HttpGet("all-plans-levels-semesters-courses/{planId}/{academicYearId}")]
    public async Task<IActionResult> GetAllPlansLevelsSemestersAsync(int planId, int academicYearId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAllPlansLevelsSemesters(planId, academicYearId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    // use GetCoursesByPlanIdAsync  
    [HttpGet("All-coursesTable-in-plan-level-semester/{planId}/{studyLevelId}/{semesterId}/{AcademicYearId}")]
    public async Task<IActionResult> GetCoursesByPlanIdAsync(int planId, int studyLevelId, int semesterId, int AcademicYearId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCoursesByPlanIdAsync(planId, studyLevelId, semesterId, AcademicYearId, cancellationToken);
        return Ok(result);
    }
    // use UpdateAcademicYearStatus
    [HttpPut("update-academic-year-status/{id}")]
    public async Task<IActionResult> UpdateAcademicYearStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateAcademicYearStatus(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetAllDeletedTeachersAsync
    [HttpGet("All-Deleted-Teachers")]
    public async Task<IActionResult> GetAllDeletedTeachers(CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.GetAllDeletedTeachersAsync(cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPut("Active-Teacher/{TeacherId:int}")]
    public async Task<IActionResult> ActiveTeacher(int TeacherId, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.ActiveTeacherAsync(TeacherId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetAllAdminsAsync
    [HttpGet("All-Admins/{SuperAdminId:int}")]
    public async Task<IActionResult> GetAllAdmins(int SuperAdminId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAllAdminsAsync(SuperAdminId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use DeleteAdminByIdAsync
    [HttpDelete("delete-admin/{id:int}/{SuperAdminId:int}")]
    public async Task<IActionResult> DeleteAdminByIdAsync(int id, int SuperAdminId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteAdminByIdAsync(id, SuperAdminId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetAdminDeshboardDataAsync 
    [ProducesResponseType(typeof(AdminDeshboardDto), StatusCodes.Status200OK)]
    [HttpGet("admin-deshboard")]
    public async Task<IActionResult> GetAdminDeshboardDataAsync(CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAdminDeshboardDataAsync(cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    // use GetAllStudentApplyByLevelAsync
    [HttpGet("All-Student-Apply-By-Level")]
    public async Task<IActionResult> GetAllStudentApplyByLevelAsync( CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAllStudentApplyByLevelAsync(cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use RemoveStudentApplyByIdAsync
    [HttpDelete("Remove-Student-Apply/{studentApplyId}")]
    public async Task<IActionResult> RemoveStudentApplyByIdAsync(int studentApplyId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.RemoveStudentApplyByIdAsync(studentApplyId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // use GetAllStudentsByStudyLevelsAsync
    [HttpGet("All-Students-By-Study-Levels/{levelId}")]
    public async Task<IActionResult> GetAllStudentsByStudyLevelsAsync(int levelId , CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAllStudentsByStudyLevelsAsync(levelId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
