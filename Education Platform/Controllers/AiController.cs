using Education_Platform.AI_Models;
using Education_Platform.Entity.Courses;
using Education_Platform.Models;
using Education_Platform.Services.Ai_services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading;

namespace Education_Platform.Controllers;
[Route("api/[controller]")]
[ApiController]
//[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

public class AiController : ControllerBase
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
    public AiController(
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

    #region --- Upload and Options Pages ---
    [HttpPost("Get-fileCoures/{CourseDetailId:int}")]
    public async Task<IActionResult> Upload(int CourseDetailId, CancellationToken cancellationToken = default)
    {

        //var course = await _dbcontext.CourseDetails
        //    .SingleOrDefaultAsync(i => i.CourseId == courseId && i.Lecture == lec , cancellationToken);
        var course = await _dbcontext.CourseDetails
           .FirstOrDefaultAsync(i => i.Id == CourseDetailId, cancellationToken);
         if (course == null)
            return BadRequest("No Course not found");

        var filename = course.Summary;

        if (filename == null || filename.Length == 0)
        {
            return BadRequest("No file selected or file is empty.");
        }


        var filePath = Path.Combine(_filesPath, filename);

        // Get the sourceId for ChatPDF services
        var sourceId = await _chatPdfService.UploadPdfAndGetSourceIdAsync(filePath);

        // Save both the sourceId and the file path for the next step's options
        course.sourceId = sourceId;
        course.UploadedFilePath = filePath;

        _dbcontext.CourseDetails.Update(course);
        await _dbcontext.SaveChangesAsync(cancellationToken);

        return Ok();
    }



    #endregion

    #region --- Chat Feature Actions ---

    [HttpGet("New-chat/{CourseDetailId:int}")]
    public async Task<IActionResult> Chat(int CourseDetailId, CancellationToken cancellationToken = default)
    {
        //var course = await _dbcontext.CourseDetails
        //.SingleOrDefaultAsync(i => i.CourseId == courseId && i.Lecture == lec , cancellationToken);

        var course = await _dbcontext.CourseDetails
         .FirstOrDefaultAsync(i => i.Id == CourseDetailId, cancellationToken);

        if (course == null)
            return BadRequest("No Course not found");

        var filename = course.Summary;

        if (filename == null || filename.Length == 0)
        {
            return BadRequest("No file selected or file is empty.");
        }
        if (course.sourceId == null)
        {
            return BadRequest("sourceId is empty.");
        }

        var sourceId = course.sourceId;

        var model = new ChatViewModel
        {
            SourceId = sourceId,
            Messages = new List<ChatMessage> { new ChatMessage { Role = "bot", Content = "PDF loaded successfully! Ask me anything about the document." } }
        };
        HttpContext.Session.SetString("ChatHistory", JsonSerializer.Serialize(model.Messages));
        return Ok(model);
    }

    [HttpPost("Start-chat")]
    public async Task<IActionResult> Chat(ChatViewModel model, CancellationToken cancellationToken = default)
    {
        var historyJson = HttpContext.Session.GetString("ChatHistory");
        var history = (historyJson != null) ? JsonSerializer.Deserialize<List<ChatMessage>>(historyJson) : new List<ChatMessage>();

        history.Add(new ChatMessage { Role = "user", Content = model.NewMessage });

        // Filter history to only include roles the API understands
        var apiHistory = history.Where(m => m.Role == "user" || m.Role == "assistant").ToList();
        var botResponse = await _chatPdfService.SendMessageAsync(model.SourceId, apiHistory);
        history.Add(botResponse);

        model.Messages = history;
        model.NewMessage = "";

        HttpContext.Session.SetString("ChatHistory", JsonSerializer.Serialize(history));
        return Ok(model);
    }


    // --- ADD THESE TWO ACTIONS ---

    [HttpGet("New-Quiz/{CourseDetailId:int}")]
    public async Task<IActionResult> Quiz(int CourseDetailId, CancellationToken cancellationToken = default)
    {
        var course = await _dbcontext.CourseDetails
          .FirstOrDefaultAsync(i => i.Id == CourseDetailId, cancellationToken);
        if (course == null)
            return BadRequest("No Course not found");

        var filename = course.Summary;

        if (filename == null || filename.Length == 0)
        {
            return BadRequest("No file selected or file is empty.");
        }

        if (course.sourceId == null)
        {
            return BadRequest("sourceId is empty.");
        }

        var sourceId = course.sourceId;

        try
        {
            // 1. Call the service to get the raw JSON
            string quizJson = await _chatPdfService.GenerateQuizJsonAsync(sourceId);

            // 2. Deserialize the JSON into our C# objects
            var quizData = JsonSerializer.Deserialize<QuizData>(quizJson);

            if (quizData == null || quizData.McqQuestions == null || quizData.TrueFalseQuestions == null)
            {
                // Handle cases where the AI gives bad JSON
                // TempData["ErrorMessage"] = "The AI failed to generate a valid quiz. Please try again.";
                return BadRequest("The AI failed to generate a valid quiz. Please try again.");
            }

            // 3. Store the complete quiz data (with answers) securely in the session
            HttpContext.Session.SetString("QuizAnswers", quizJson);

            // 4. Create the view model and pass it to the view
            var model = new QuizViewModel
            {
                SourceId = sourceId,
                McqQuestions = quizData.McqQuestions,
                TrueFalseQuestions = quizData.TrueFalseQuestions,
                IsSubmitted = false
            };

            return Ok(model);
        }
        catch (Exception ex)
        {
            // TempData["ErrorMessage"] = $"An error occurred while generating the quiz: {ex.Message}";
            return BadRequest("An error occurred while generating the quiz: " + ex.Message);
            //     return RedirectToAction("PostUpload");
        }
    }

    [HttpPost("Quiz-Result")]
    public async Task<IActionResult> Quiz(QuizViewModel submittedModel , CancellationToken cancellationToken = default)
    {
        // 1. Get the complete, correct quiz data from the session
        var correctQuizJson = HttpContext.Session.GetString("QuizAnswers");
        if (correctQuizJson == null)
        {
            //TempData["ErrorMessage"] = "Your session has expired. Please generate the quiz again.";
            return BadRequest("Your session has expired. Please generate the quiz again.");
            // return RedirectToAction("PostUpload");
        }
        var correctQuiz = JsonSerializer.Deserialize<QuizData>(correctQuizJson);

        int score = 0;

        // 2. Score the MCQ Questions
        for (int i = 0; i < correctQuiz.McqQuestions.Count; i++)
        {
            if (submittedModel.McqQuestions[i].UserAnswer == correctQuiz.McqQuestions[i].CorrectAnswer)
            {
                score++;
            }

            // --- THIS IS THE FIX ---
            // Repopulate the submitted model with the full question data from our session copy.
            submittedModel.McqQuestions[i].Question = correctQuiz.McqQuestions[i].Question;
            submittedModel.McqQuestions[i].Options = correctQuiz.McqQuestions[i].Options; // This prevents the null reference
            submittedModel.McqQuestions[i].CorrectAnswer = correctQuiz.McqQuestions[i].CorrectAnswer;
            // -----------------------
        }

        // 3. Score the True/False Questions
        for (int i = 0; i < correctQuiz.TrueFalseQuestions.Count; i++)
        {
            if (submittedModel.TrueFalseQuestions[i].UserAnswer == correctQuiz.TrueFalseQuestions[i].CorrectAnswer)
            {
                score++;
            }

            // --- ALSO FIX HERE ---
            // Repopulate the True/False questions as well.
            submittedModel.TrueFalseQuestions[i].Question = correctQuiz.TrueFalseQuestions[i].Question;
            submittedModel.TrueFalseQuestions[i].CorrectAnswer = correctQuiz.TrueFalseQuestions[i].CorrectAnswer;
            // ---------------------
        }

        // 4. Prepare the now fully-populated model for the results view
        submittedModel.IsSubmitted = true;
        submittedModel.Score = score;

        return Ok(submittedModel);
    }

    //#endregion

    //#region --- Summarize Feature Actions ---

    [HttpGet("New-Summarize/{CourseDetailId:int}")]
    public async Task<IActionResult> Summarize(int CourseDetailId, CancellationToken cancellationToken = default)
    {


        var course = await _dbcontext.CourseDetails
             .FirstOrDefaultAsync(i => i.Id == CourseDetailId , cancellationToken);
        if (course == null)
            return BadRequest("No Course not found");

        var filename = course.Summary;

        if (filename == null || filename.Length == 0)
        {
            return BadRequest("No file selected or file is empty.");
        }

        if (course.sourceId == null)
        {
            return BadRequest("sourceId is empty.");
        }

        var sourceId = course.sourceId;

        var model = new SummarizeViewModel { SourceId = sourceId };
        return Ok(model);
    }

    [HttpPost("Start-Summarize")]
    public async Task<IActionResult> Summarize(SummarizeViewModel model, CancellationToken cancellationToken = default)
    {


        if (model.WordCount <= 0)
        {
            return BadRequest("Word count must be greater than zero.");
        }
        
        if (model.SourceId == null)
        {
            return BadRequest("SourceId is required.");
        }

        try
        {
            model.Summary = await _chatPdfService.SummarizePdfAsync(model.SourceId, model.WordCount);
        }
        catch (Exception ex)
        {
            model.Summary = $"An error occurred: {ex.Message}";
        }
        return Ok(model);
    }

    #endregion

    #region --- Translate Feature Actions ---

    [HttpGet("New-Translate/{CourseDetailId:int}")]
    public async Task<IActionResult> Translate(int CourseDetailId, CancellationToken cancellationToken = default)
    {


        var course = await _dbcontext.CourseDetails
            .FirstOrDefaultAsync(i => i.Id == CourseDetailId, cancellationToken);
        if (course == null)
            return BadRequest("No Course not found");

        var filename = course.Summary;

        if (filename == null || filename.Length == 0)
        {
            return BadRequest("No file selected or file is empty.");
        }

        if (course.sourceId == null)
        {
            return BadRequest("sourceId is empty.");
        }


        var filePath = course.UploadedFilePath;
        if (string.IsNullOrEmpty(filePath)) { return RedirectToAction("Index"); }

        var model = new TranslateViewModel { UploadedFilePath = filePath };
        // TempData.Keep("UploadedFilePath");
        return Ok(model);
    }

    [HttpPost("Start-Translate")]
    public async Task<IActionResult> Translate(TranslateViewModel model, CancellationToken cancellationToken = default)
    {
        // Always re-populate the languages list in case the page needs to be re-rendered with an error
        model.Languages = new TranslateViewModel().Languages;


        try
        {
            var result = await _translationService.TranslatePdfAsync(model.UploadedFilePath, model.SelectedLanguageCode);
            model.Translation = result.Translation;
            model.DetectedLanguageInfo = result.DetectedLanguageInfo;
            model.Transliteration = result.Transliteration;
        }
        catch (Exception ex)
        {
            model.Translation = $"An error occurred: {ex.Message}";
        }
        return Ok(model);
    }
    #endregion
}