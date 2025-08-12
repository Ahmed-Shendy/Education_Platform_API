using Education_Platform.Entity.Admin;
using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Plans;
using Education_Platform.Entity.Shared;
using Education_Platform.Entity.Student;
using Education_Platform.Pagnations;

namespace Education_Platform.Services.IServices;

public interface    IAdminServices
{
    Task<Result<bool>> CreateAdminAsync(CreateAdmin request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateAdminAsync(UpdateAdmin request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAdminAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateAcademicYearAsync(CreateAcademicYear request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAcademicYearAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<UpdateAdmin>> GetAdminAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteStudyLevelAsync(int id, CancellationToken cancellationToken = default);
    //****** 1

    Task<Result<bool>> CreateStageAsync(CreateStage request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateStudyLevelAsync(CreateStudyLevel request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreatePlan_LevelsAsync(CreatePlan_Levels request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdatePlan_LevelsAsync(UpdatePlan_Levels request, CancellationToken cancellationToken = default);

    Task<Result<bool>> AddExamAsync(CreateExam request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateExamAsync(UpdateExam request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteExamAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteStageAsync(int id, CancellationToken cancellationToken = default);

    // ****** 2
    Task<Result<bool>> AddTeacherToStudyLevelAsync(int teacherId, int studyLevelId, CancellationToken cancellationToken = default);

    Task<Result<bool>> AddTeacherToCourseAsync(int teacherId, int courseId, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddLecToScheduleAsync(AddScheduleLec request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateLecToScheduleAsync(UpdateScheduleLec request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteLecToScheduleAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateScheduleAsync(CreateSchedule request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateScheduleAsync(UpdateSchedule request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteScheduleAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateJobDiscountAsync(CreateJobDiscount request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateJobDiscountAsync(UpdateJobDiscount request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteJobDiscountAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreateDiscountCodeAsync(CreateDiscountCode request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateDiscountCodeAsync(UpdateDiscountCode request, CancellationToken cancellationToken = default);
    Task<Result<bool>> ToggleDiscountCodeStatusAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteDiscountCodeAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> AddStudentToSchoolClassAsync(int studentId, int schoolClassId, CancellationToken cancellationToken = default);
    Task<Result<bool>> RemoveStudentFromSchoolClassAsync(int studentId, CancellationToken cancellationToken = default);


    // ****** 3
    Task<Result<ImportResult>> ImportStudentsFromExcel(IFormFile file, CancellationToken cancellationToken = default);

    Task<Result<FileUploadResult>> UploadStudentFiles(List<IFormFile> files);


    // ****** 4
    Task<Result<PaginatedList<StudentApplication>>> GetAllStudentsApplicationsAsync(RequestFilters requestFilters, CancellationToken cancellationToken = default);

    Task<Result<bool>> RejectionStudentApplicationAsync(int studentId, CancellationToken cancellationToken = default);
    Task<Result<bool>> AcceptStudentApplicationAsync(int studentId, CancellationToken cancellationToken = default);


    Task<Result<List<StudyLevelWithSchoolClasses>>> GetAllStudyLevelsWithSchoolClassesAsync(CancellationToken cancellationToken = default);
    Task<Result<SchoolClassDetails>> GetSchoolClassDetailsAsync(int schoolClassId, CancellationToken cancellationToken = default);
    Task<Result<classSchedule>> GetClassScheduleAsync(int schoolClassId, DateOnly? date = null, CancellationToken cancellationToken = default);

    // *****
    Task<Result<PaginatedList<ParentJobDiscountRequestDto>>> GetAllParentJobDiscountRequestsAsync(RequestFilters filters, CancellationToken cancellationToken = default);
    Task<Result<bool>> AcceptParentJobDiscountRequestAsync(int parentId, int jobId, CancellationToken cancellationToken = default);
    Task<Result<bool>> RejectParentJobDiscountRequestAsync(int parentId, CancellationToken cancellationToken = default);

    // ***** 5
    Task<Result<List<Job_DiscountDisplay>>> GetAllJobDiscountsAsync(CancellationToken cancellationToken = default);
    Task<Result<List<DiscountCodeDisplay>>> GetAllDiscountCodesAsync(CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateDiscountCodeStatus(int DiscountCodeId, CancellationToken cancellationToken = default);
    Task<Result<List<StudyLevelStudentsDto>>> GetStudentsByStudyLevelsInOnlinPlanAsync(CancellationToken cancellationToken = default);
    Task<Result<List<StudyLevelStudentsToCoursesDto>>> GetStudentsByStudyLevelsInOnlinCoursesAsync(CancellationToken cancellationToken = default);


    // ****** 6
    Task<Result<AddStudentToSchoolClassInOnlinPlanResponse>> AddStudentToSchoolClassInOnlinPlanAsync(AddStudentToSchoolClass request, CancellationToken cancellationToken = default);
    Task<Result<AddStudentToTeacherInPlanResponse>> AddStudentToTeacherInPlanAsync(
    AddStudentToTeacherRequest request,
    CancellationToken cancellationToken = default);


}


public interface IPlanServices
{
    Task<Result<bool>> CreatePlanAsync(CreatePlan createPlan, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeletePlanAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdatePlanAsync(All_Plans request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeletePlanLevelAsync(int planId, int studyLevelId, CancellationToken cancellationToken = default);
    Task<Result<List<PlanDetails>>> GetPlanDetailsAsync(int planId, CancellationToken cancellationToken = default);
    Task<Result<List<OnlinCoursePlanDetails>>> GetOnlinCoursesPlanLevelsAsync(int planId, CancellationToken cancellationToken = default);
    Task<Result<PlanCourseDetails>> GetCoursesInStudyLevelAsync(int planId, int studyLevelId, CancellationToken cancellationToken = default);

}