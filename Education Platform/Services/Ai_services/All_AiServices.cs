using Education_Platform.AI_Models;
using Education_Platform.Models;

namespace Education_Platform.Services.Ai_services;

public class All_AiServices : IAll_AiServices
{


    // Declare all required services at the class level
    private readonly IWebHostEnvironment _hostingEnvironment;
    private readonly IChatPdfService _chatPdfService;
    private readonly ITranslationService _translationService;
    private readonly ApplicationDbContext _dbcontext;
    private readonly string _imagesPath;
    private readonly string _filesPath;

    /// <summary>
    /// The constructor accepts all three required services.
    /// ASP.NET's Dependency Injection system will provide instances of these services.
    /// </summary>
    public All_AiServices(
        IWebHostEnvironment hostingEnvironment,
        IChatPdfService chatPdfService,
        ITranslationService translationService, 
        IWebHostEnvironment webHostEnvironment, 
        ApplicationDbContext applicationDbContext)
    {
        _hostingEnvironment = hostingEnvironment;
        _chatPdfService = chatPdfService;
        _translationService = translationService;
        this._dbcontext = applicationDbContext;
        _imagesPath = $"{_hostingEnvironment.WebRootPath}/images"; // Set the images path
        _filesPath = $"{_hostingEnvironment.WebRootPath}/files"; // Set the files path
    }

    public async Task<Result> UploadFiles(int courseId, int lec)
    {
        var course = await _dbcontext.CourseDetails
           .SingleOrDefaultAsync(i => i.CourseId == courseId && i.Lecture == lec);
        if (course == null)
            return Result.Failure(AiErrors.CourseNotFoundError);

        var filename = course.Summary;

        if (filename == null || filename.Length == 0)
        {
            return Result.Failure(AiErrors.NoFileSelectedOrEmptyError);
        }


        var filePath = Path.Combine(_filesPath, filename);

        // Get the sourceId for ChatPDF services
        var sourceId = await _chatPdfService.UploadPdfAndGetSourceIdAsync(filePath);

        // Save both the sourceId and the file path for the next step's options
        course.sourceId = sourceId;
        course.UploadedFilePath = filePath;

        _dbcontext.CourseDetails.Update(course);
        await _dbcontext.SaveChangesAsync();

        return Result.Success();
    }
         
            









}


