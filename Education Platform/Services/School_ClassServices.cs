using Education_Platform.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace Education_Platform.Services;

public class School_ClassServices(ApplicationDbContext applicationDbContext) : ISchool_ClassServices
{
    private readonly ApplicationDbContext _dbContext = applicationDbContext;

    // add School_Class
    public async Task<Result<bool>> CreateSchoolClassAsync(CreateSchoolClass request, CancellationToken cancellationToken = default)
    {
        var schoolClass = new School_Class
        {
            Name = request.Name,
            Capacity = request.Capacity ?? null,
            StudyLevelId = request.StudyLevelId, // Assuming StudyLevelId is part of CreateSchoolClass
        };
        await _dbContext.school_Classes.AddAsync(schoolClass, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success(true);
    }

    // update School_Class
    public async Task<Result<bool>> UpdateSchoolClassAsync(UpdateSchoolClass request, CancellationToken cancellationToken = default)
    {
        var schoolClass = await _dbContext.school_Classes
            .FirstOrDefaultAsync(sc => sc.Id == request.Id, cancellationToken);
        if (schoolClass == null)
        {
            return Result.Failure<bool>(SchoolClassErrors.SchoolClassNotFoundError);
        }
        // Update properties
        schoolClass.Name = request.Name;
        schoolClass.Capacity = request.Capacity ?? null;
        schoolClass.StudyLevelId = request.StudyLevelId; // Assuming StudyLevelId is part of UpdateSchoolClass
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
          //  _logger.LogError(ex, "Error updating school class");
            return Result.Failure<bool>(SchoolClassErrors.SchoolClassUpdateError);
        }
    }
    // delete School_Class
    public async Task<Result<bool>> DeleteSchoolClassAsync(int id, CancellationToken cancellationToken = default)
    {
        var schoolClass = await _dbContext.school_Classes
            .FirstOrDefaultAsync(sc => sc.Id == id, cancellationToken);
        if (schoolClass == null)
        {
            return Result.Failure<bool>(SchoolClassErrors.SchoolClassNotFoundError);
        }
        try
        {
            _dbContext.school_Classes.Remove(schoolClass);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            //_logger.LogError(ex, "Error deleting school class");
            return Result.Failure<bool>(SchoolClassErrors.SchoolClassDeleteError);
        }
    }

    // display all School_Classes
    //public async Task<Result<List<School_Class>>> GetAllSchoolClassesAsync(CancellationToken cancellationToken = default)
    //{
    //    try
    //    {
    //        var schoolClasses = await _dbContext.school_Classes.ToListAsync(cancellationToken);
    //        return Result.Success(schoolClasses);
    //    }
    //    catch (Exception ex)
    //    {
    //        //_logger.LogError(ex, "Error retrieving school classes");
    //        return Result.Failure<List<School_Class>>(SchoolClassErrors.SchoolClassRetrievalError);
    //    }
    //}




}
