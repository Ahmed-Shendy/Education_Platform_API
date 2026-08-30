using Education_Platform.Configuration;
using Education_Platform.Entity.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Reflection.Emit;

namespace Education_Platform.Models.DbContext;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
    : IdentityDbContext<User, UserRole, string>(options)
{
    //public ApplicationDbContext()
    //{
    //}

    //public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    //   : base(options)
    //{
    //}


    // Main entities


    public DbSet<RefreshToken> refreshTokens { get; set; }

    public DbSet<ErrorLog> ErrorLogs { get; set; }
    public DbSet<ScheduleTime> ScheduleTimes { get; set; }

    public DbSet<ScheduleDayes> scheduleDayes { get; set; }

    public DbSet<CoursesPlan> coursesPlans { get; set; }
    public DbSet<AcademicYearSemester> academicYearSemesters { get; set; }
    public DbSet<ContactUs> contactUs { get; set; }
    public DbSet<School_Class> school_Classes { get; set; }
    public DbSet<Discount_Code> discount_Codes { get; set; }
    public DbSet<Job_Discount> job_Discounts { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Parent> Parents { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Plan> Plans { get; set; }
    public DbSet<Semester> Semesters { get; set; }
    public DbSet<StudyLevel> StudyLevels { get; set; }
    public DbSet<AcademicYear> AcademicYears { get; set; }
    public DbSet<AcademicSchedule> AcademicSchedules { get; set; }
    public DbSet<Stage> Stages { get; set; }

    //public DbSet<User> Users { get; set; }


    // Junction tables

    //public DbSet<CourseCartoon_video> courseCartoon_Videos { get; set; }

    // for test 
    public DbSet<StudentApply> studentApplies { get; set; }

    public DbSet<StudentApplyCourse> StudentApplyCourses { get; set; }




    public DbSet<StudentAttendance> studentAttendances { get; set; }
    public DbSet<ScheduleTeacherCourse> ScheduleTeacherCourses { get; set; }
    public DbSet<TeacherStudyLevel> TeacherStudyLevels { get; set; }
  //  public DbSet<TeacherSemester> TeacherSemesters { get; set; }
    public DbSet<TeacherCourse> TeacherCourses { get; set; }
    public DbSet<StudentCourse> StudentCourses { get; set; }
    public DbSet<CourseDetail> CourseDetails { get; set; }
    public DbSet<Plans_Levels> plans_Levels { get; set; }
    public DbSet<ParentJob> ParentJobs { get; set; }
    public DbSet<ParentPhone> ParentPhones { get; set; }
    public DbSet<TeacherPhone> TeacherPhones { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        // to apply oll Configurations in anther classes
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());


        modelBuilder.Entity<User>(entity =>
        {
            // 1.إنشاء المستخدم Admin
         //   var passwordHasher = new PasswordHasher<User>();
            entity.HasData(new User
            {
                Id = DefaultUsers.AdminId,
                FirstName = "Admin",
                LockoutEnabled = true,
                SecondName = "Platform",
                SSN = "12345678901234", // رقم الهوية الاجتماعية الافتراضي
                Email = DefaultUsers.AdminEmail,
                UserName = DefaultUsers.AdminEmail,
                NormalizedUserName = DefaultUsers.AdminEmail.ToUpper(),
                NormalizedEmail = DefaultUsers.AdminEmail.ToUpper(),
                Password = DefaultUsers.AdminPassword,
                SecurityStamp = DefaultUsers.AdminSecurityStamp,
                ConcurrencyStamp = DefaultUsers.AdminConcurrencyStamp,
                EmailConfirmed = true,
                PasswordHash = DefaultUsers.AdminPasswordhash,

            });
            

        });

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasData(
                 new Admin
                 {
                     Id = 111, // Assuming this is the first admin
                     Phone = "01012345678",
                     Job = "System Administrator",
                     UserId = DefaultUsers.AdminId
                 }
            );
        });



        modelBuilder.Entity<UserRole>(entity =>
        {

            entity.ToTable("AspNetRoles");

            entity.Property(e => e.Id).HasMaxLength(450);
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.NormalizedName).HasMaxLength(256);
            entity.Property(e => e.ConcurrencyStamp).HasMaxLength(256);
            entity.HasKey(e => e.Id);

            entity.HasData([
                    new UserRole
                    {
                            Id = DefaultRoles.TeacherRoleId,
                            Name = DefaultRoles.Teacher,
                            NormalizedName = DefaultRoles.Teacher.ToUpper(),
                            ConcurrencyStamp = DefaultRoles.TeacherRoleConcurrencyStamp ,
                            IsDefault = false,
                            IsDeleted = false

                    },
                    new UserRole
                    {
                        Id = DefaultRoles.StudentRoleId,
                        Name = DefaultRoles.Student,
                        NormalizedName = DefaultRoles.Student.ToUpper(),
                        ConcurrencyStamp = DefaultRoles.StudentRoleConcurrencyStamp,
                        IsDefault = true,
                        IsDeleted = false
                    },
                    new UserRole
                    {
                        Id = DefaultRoles.ParentId,
                        Name = DefaultRoles.Parent,
                        NormalizedName = DefaultRoles.Parent.ToUpper(),
                        ConcurrencyStamp = DefaultRoles.ParentRoleConcurrencyStamp,
                        IsDefault = false,
                        IsDeleted = false
                    },
                    new UserRole    
                    {
                        Id = DefaultRoles.AdminRoleId,
                        Name = DefaultRoles.Admin,
                        NormalizedName = DefaultRoles.Admin.ToUpper(),
                        ConcurrencyStamp = DefaultRoles.AdminRoleConcurrencyStamp,
                        IsDefault = false,
                        IsDeleted = false
                    }
            ]);
        });

        // Configure IdentityUserLogin<TKey> (AspNetUserLogins)
        modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });
            entity.ToTable("IdentityUserLogin");

        });

        // Configure IdentityUserRole<TKey> (AspNetUserRoles)
        modelBuilder.Entity<IdentityUserRole<string>>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId });
            entity.ToTable("IdentityUserRole");
            entity.HasData(new IdentityUserRole<string>
            {
                UserId = DefaultUsers.AdminId, // Use the Admin user ID from DefaultUsers
                RoleId = DefaultRoles.AdminRoleId // Use the Admin role ID from DefaultRoles
            });
        });

        // Configure IdentityUserToken<TKey> (AspNetUserTokens)
        modelBuilder.Entity<IdentityUserToken<string>>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });
            entity.ToTable("IdentityUserToken");

        });

        // Configure IdentityRoleClaim<TKey> (AspNetRoleClaims)
        modelBuilder.Entity<IdentityRoleClaim<string>>(entity =>
        {
            entity.HasKey(e => e.Id); // Primary key is already defined, but adding explicitly for consistency
            entity.ToTable("IdentityRoleClaim");

        });

        // Configure IdentityUserClaim<TKey> (AspNetUserClaims)
        modelBuilder.Entity<IdentityUserClaim<string>>(entity =>
        {
            entity.HasKey(e => e.Id); // Primary key is already defined, but adding explicitly for consistency
            entity.ToTable("IdentityUserClaim");

        });



        base.OnModelCreating(modelBuilder);
       

    }


}
