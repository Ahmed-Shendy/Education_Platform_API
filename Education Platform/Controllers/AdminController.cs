using Education_Platform.Entity.Admin;
using Education_Platform.Entity.ContactUs;
using Education_Platform.Entity.Courses;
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
//[Authorize(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin, AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

public class AdminController (
    IAdminServices adminServices ,
    IContactUsServices contactUsServices,
    ITeacherServices teacherServices,
    ISchool_ClassServices school_ClassServices,
    ICourseServices courseServices) : ControllerBase
{
    private readonly IAdminServices adminServices = adminServices;
    private readonly IContactUsServices contactUsServices = contactUsServices;
    private readonly ITeacherServices teacherServices = teacherServices;
    private readonly ISchool_ClassServices school_ClassServices = school_ClassServices;
    private readonly ICourseServices courseServices = courseServices;

    [HttpPost("create-Admin")]
    public async Task<IActionResult> CreateAdminAsync([FromBody] CreateAdmin request, CancellationToken cancellationToken = default)
    {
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
        var result = await adminServices.CreatePlanAsync(createPlan, cancellationToken);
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
    [HttpDelete("delete-plan/{id}")]
    public async Task<IActionResult> DeletePlanAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeletePlanAsync(id, cancellationToken);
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
    [HttpPost("add-course-to-academic-year/{courseId}/{academicYearId}")]
    public async Task<IActionResult> AddCourseToAcademicYearAsync(int courseId, int academicYearId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.AddCourseToAcademicYearAsync(courseId, academicYearId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("add-exam")]
    public async Task<IActionResult> AddExamAsync([FromForm] CreateExam request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AddExamAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("update-exam")]
    public async Task<IActionResult> UpdateExamAsync([FromForm] UpdateExam request, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.UpdateExamAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("delete-exam/{id}")]
    public async Task<IActionResult> DeleteExamAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteExamAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPost("add-teacher-to-study-level/{teacherId}/{studyLevelId}")]
    public async Task<IActionResult> AddTeacherToStudyLevelAsync(int teacherId, int studyLevelId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AddTeacherToStudyLevelAsync(teacherId, studyLevelId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // [HttpDelete("remove-teacher-from-study-level/{teacherId}/{studyLevelId}")]
    // public async Task<IActionResult> RemoveTeacherFromStudyLevelAsync(int teacherId, int studyLevelId, CancellationToken cancellationToken = default)
    //[HttpPost("add-teacher-to-semester/{teacherId}/{semesterId}")]
    //public async Task<IActionResult> AddTeacherToSemesterAsync(int teacherId, int semesterId, CancellationToken cancellationToken = default)
    //{
    //    var result = await adminServices.AddTeacherToSemesterAsync(teacherId, semesterId, cancellationToken);
    //    return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    //}
    [HttpPost("add-teacher-to-course/{teacherId}/{courseId}")]
    public async Task<IActionResult> AddTeacherToCourseAsync(int teacherId, int courseId, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.AddTeacherToCourseAsync(teacherId, courseId, cancellationToken);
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
    [HttpDelete("delete-schedule/{id}")]
    public async Task<IActionResult> DeleteScheduleAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await adminServices.DeleteScheduleAsync(id, cancellationToken);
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
            worksheet.Cells[1, 3].Value = "Country";
            worksheet.Cells[1, 4].Value = "Governorate";
            worksheet.Cells[1, 5].Value = "Birth Date (MM/dd/yyyy)";
            worksheet.Cells[1, 6].Value = "Gender";
            worksheet.Cells[1, 7].Value = "Phone Number";
            worksheet.Cells[1, 8].Value = "SSN";
            worksheet.Cells[1, 9].Value = "Email";
            worksheet.Cells[1, 10].Value = "Password";

            // بيانات الأمثلة
            var sampleData = new List<string[]>
        {
            new[] { "Ahmed", "Mohamed", "Egypt", "Cairo", "07/15/2003", "male", "01001234567", "12345678901234", "ahmed@gmail.com", "P@ssw0rd123" },
            new[] { "Sara", "Ali", "Egypt", "Alexandria", "03/22/2002", "female", "01111234567", "98765432109876", "sara@example.com", "Sara123$" },
            new[] { "Mahmoud", "Samy", "Egypt", "Giza", "11/05/2001", "male", "01221234567", "45678901234567", "mahmoud@domain.com", "M@hmoud2023" },
            new[] { "Mona", "Hany", "Egypt", "Luxor", "09/30/2004", "female", "01551234567", "34567890123456", "mona.hany@mail.com", "Mon@789!" }
        };

            for (int i = 0; i < sampleData.Count; i++)
            {
                for (int j = 0; j < sampleData[i].Length; j++)
                {
                    worksheet.Cells[i + 2, j + 1].Value = sampleData[i][j];
                }
            }

            // تنسيق رأس الجدول
            using (var range = worksheet.Cells[1, 1, 1, 10])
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


    [HttpPost("create-course-detail")]
    public async Task<IActionResult> CreateCourseDetailAsync([FromForm] AddCourseDetail request, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.CreateCourseDetailAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpPut("Update-CourseDetail")]
    public async Task<IActionResult> UpdateCourseDetailAsync([FromForm] AddCourseDetail request, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.UpdateCourseDetailAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("Get-CourseVideo")]
    public async Task<IActionResult> GetVideoStreamAsync(int CourseId, int Lec, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetVideoStream(CourseId , Lec , cancellationToken);
        return result.IsSuccess ? File(result.Value.FileStream, result.Value.ContentType) 
            : result.ToProblem();
    }

    [HttpDelete("Delete-CourseDetail")]
    public async Task<IActionResult> DeleteCourseDetailAsync(int CourseId, int Lec, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.DeleteCourseDetailAsync(CourseId , Lec, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpGet("Get-CourseDetail")]
    public async Task<IActionResult> GetCourseDetailAsync(int courseId, int lec, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCourseDetail(courseId, lec, cancellationToken);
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
    public async Task<IActionResult> SolveUserProblemAsync(UserProblemResponse response , CancellationToken cancellationToken = default)
    {
        var result = await contactUsServices.ResolveProblemAsync( response, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    [HttpDelete("Delete-UserProblem/{problemId}")]
    public async Task<IActionResult> DeleteUserProblemAsync(int problemId, CancellationToken cancellationToken = default)
    {
        var result = await contactUsServices.DeleteProblemByAdminAsync(problemId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
    // add AddTeacherToSchoolClassAsync
    [HttpPost("teacher-to-class/{teacherId}/{schoolClassId}")]
    public async Task<IActionResult> AddTeacherToSchoolClassAsync(int teacherId, int schoolClassId, CancellationToken cancellationToken = default)
    {
        var result = await teacherServices.AddTeacherToSchoolClassAsync(teacherId, schoolClassId, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    // add GetCoursesByStudyLevelAsync
    [HttpGet("Courses-StudyLevel/{studyLevelId}")]
    public async Task<IActionResult> GetCoursesByStudyLevel(int studyLevelId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCoursesByStudyLevelAsync(studyLevelId, cancellationToken);
        return Ok(result);
    }
    // add GetCoursesByPlanId
    [HttpGet("Courses-Plan/{planId}/{studyLevelId}/{semesterId}")]
    public async Task<IActionResult> GetCoursesByPlanId(int planId, int studyLevelId, int semesterId, CancellationToken cancellationToken = default)
    {
        var result = await courseServices.GetCoursesByPlanIdAsync(planId, studyLevelId, semesterId, cancellationToken);
        return Ok(result);
    }
    // GetAllStudentsAsync
    [HttpGet("All-Applications")]
    public async Task<IActionResult> GetAllApplicationsAsync(CancellationToken cancellationToken = default)
    {
        var result = await adminServices.GetAllStudentsApplicationsAsync(cancellationToken);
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

}
