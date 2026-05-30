using Education_Platform.Entity.Admin;
using Education_Platform.Entity.Courses;
using Education_Platform.Entity.Parent;
using Education_Platform.Entity.Student;
using Education_Platform.Entity.Teacher;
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
    Task<Result<bool>> UpdateStudyLevelAsync(UpdateStudyLevel request, CancellationToken cancellationToken = default);
    Task<Result<bool>> CreatePlan_LevelsAsync(CreatePlan_Levels request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdatePlan_LevelsAsync(UpdatePlan_Levels request, CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteStageAsync(int id, CancellationToken cancellationToken = default);

    // ****** 2
    Task<Result<bool>> AddTeacherToStudyLevelAsync(int teacherId, int studyLevelId, CancellationToken cancellationToken = default);

    Task<Result<bool>> AddTeacherToCourseAsync(int TeacherId, int courseId, CancellationToken cancellationToken = default);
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


    Task<Result<StudyLevelWithSchoolClasses>> GetAllStudyLevelsWithSchoolClassesAsync(int studyLevelId, CancellationToken cancellationToken = default);
    Task<Result<SchoolClassDetails>> GetSchoolClassDetailsAsync(int schoolClassId, CancellationToken cancellationToken = default);
    Task<Result<classSchedule>> GetClassScheduleAsync(int studyLevelId, int semesterId, int ScheduleTimeId, int? YearId = null, CancellationToken cancellationToken = default);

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

    Task<Result<AllPlansLevelsSemestersDto>> GetAllPlansLevelsSemesters(int planId, int academicYearId, CancellationToken cancellationToken);

    Task<Result<bool>> UpdateAcademicYearStatus(int academicYearId, CancellationToken cancellationToken = default);

    Task<Result<bool>> CreateScheduleDayAsync(CreateScheduleDay request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateScheduleDayAsync(UpdateScheduleDay request, CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteScheduleDayAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteTeacherFromCourseAsync(int teacherId, int courseId, CancellationToken cancellationToken = default);

    Task<Result<List<AdminDisplayDto>>> GetAllAdminsAsync(int SuperAdminId, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAdminByIdAsync(int adminId, int SuperAdminId, CancellationToken cancellationToken = default);
    Task<Result<AdminDeshboardDto>> GetAdminDeshboardDataAsync(CancellationToken cancellationToken = default);


    Task<Result<List<DisplayStudentApplyByLevel>>> GetAllStudentApplyByLevelAsync( CancellationToken cancellationToken = default);
    Task<Result<bool>> RemoveStudentApplyByIdAsync(int studentApplyId, CancellationToken cancellationToken = default);
    Task<Result<List<AllStudentDto>>> GetAllStudentsByStudyLevelsAsync(int levelId, CancellationToken cancellationToken = default);

}
