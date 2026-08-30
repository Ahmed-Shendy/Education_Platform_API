
using Education_Platform.AI_Models;
using Education_Platform.Authentication;
using Education_Platform.Entity.Student;
using Education_Platform.Services;
using Education_Platform.Services.Ai_services;
using Education_Platform.Services.IServices;
using Education_Platform.Settings;
using Hangfire;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Claims;
using System.Text;

namespace Education_Platform;

public static class DependencyInjection
{

    public static IServiceCollection AddDependencies(this IServiceCollection services,
      IConfiguration configuration)
    {

         services.AddAuthConfig(configuration);

       

        services.AddSwaggerServices().AddMetrics();
        //services.AddControllers(options =>
        //{
        //    // Configure global authorization policy
        //    options.Filters.Add(new AuthorizeFilter(new AuthorizationPolicyBuilder()
        //        .RequireAuthenticatedUser()
        //        .Build()));
        //});

        services.AddBackgroundJobsConfig(configuration);



  
        services.AddScoped< IstudentServices , StudentServices>();
        services.AddScoped<ITeacherServices , TeacherServices>();
        services.AddScoped<IParentServices, ParentServices>();
        services.AddScoped <IAdminServices, AdminServices>();
        services.AddScoped < Itoken, token>();
        services.AddScoped<IAuthenticateServices , AuthenticateServices>();
        services.AddScoped< ICourseServices, CourseServices >();
        services.AddScoped<IFileValidator, FileValidator>(); // يجب تنفيذ هذا الكلاس
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IContactUsServices, ContactUsServices>();
        services.AddHttpClient<IChatPdfService, ChatPdfService>();
        services.AddHttpClient<ITranslationService, ApyHubTranslationService>();
        services.AddScoped<ISharedServices , SharedServices>();
        services.AddScoped<ISchool_ClassServices, School_ClassServices>();
        services.AddScoped<ISubscriptionServices, SubscriptionServices>();
        services.AddScoped<IPlanServices, PlanServices>();
        services.AddSingleton<IErrorLogService, ErrorLogService>();
        services.AddScoped<BackgroundJobServiceBase>();
        // إضافة الخدمة الخلفية لتنظيف الـ RefreshTokens
       // services.AddHostedService<RefreshTokenCleanupService>();

        // use global exception handler
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        // services.AddScoped<ApplicationDbContext>();

        //services.AddIdentity<User, UserRole> ()
        //    // (options => options.SignIn.RequireConfirmedAccount = true) // Uncomment if you want to require confirmed accounts
        //    .AddEntityFrameworkStores<ApplicationDbContext>()
        //    .AddDefaultTokenProviders();

        
        services.AddIdentityCore<User>()
            .AddRoles<UserRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders()
            .AddSignInManager();

        //services.AddIdentity<User, UserRole>()
        // .AddEntityFrameworkStores<ApplicationDbContext>()
        // .AddDefaultTokenProviders();





        // Connect to the database using Entity Framework Core
        services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()));



        //services
        //    .AddMapsterConfig()
        //    .AddFluentValidationConfig();


        // Add Mapster for object mapping
        
        services.AddMapster();  // Requires Mapster.DependencyInjection
        // scan all assemblies for Mapster configurations
        TypeAdapterConfig.GlobalSettings.Scan(AppDomain.CurrentDomain.GetAssemblies());
        
       //  services.AddMapsterConfig();




        // use CORS policy
        services.AddCors(options =>
        {
            options.AddPolicy("AllowLocalhost", policy =>
            {
                policy
                 .WithOrigins("http://localhost:5173")
                 //  .AllowAnyOrigin()
                 .AllowAnyHeader()
                 .AllowAnyMethod()
                 .AllowCredentials();
            });

        });

        //.WithOrigins("https://your-google-domain.com") // استبدل بموقعك الفعلي



        // تسجيل FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddScoped<ValidationFilter>();
        // services.AddFluentValidationAutoValidation();


        services.AddHttpContextAccessor();

        services.AddDistributedMemoryCache();



        return services;
    }

    private static IServiceCollection AddAuthConfig
       (this IServiceCollection services, IConfiguration configuration)
    {
        // to make the jason value in appsting to the class value by use options pattern

        // User this way => // services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        //or use this way to validate the data annotations and validate on start app 
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // to mabe the jason value in appsting to the class value
        var jwtSettings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            //options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme; 

        })
        .AddJwtBearer(o =>
        {
            o.SaveToken = true;
   
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.Key!)),
                ValidIssuer = jwtSettings?.Issuer,
                ValidAudience = jwtSettings?.Audience,
                NameClaimType = "sub" ,
                RoleClaimType = ClaimTypes.Role 
               // ,ClockSkew = TimeSpan.Zero   // if you want no time after token expired
            };
        });

        services.AddAuthorization();

       // services.AddAuthentication();
         //.AddCookie("Identity.Application", options =>
         //{
         //    options.LoginPath = "/Auth/Login";
         //    options.LogoutPath = "/Auth/Logout";
         //    options.AccessDeniedPath = "/Auth/AccessDenied";
         //    options.SlidingExpiration = true;
         //   // options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
         //});

        // identity satting
        services.Configure<IdentityOptions>(options =>
        {

            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = true;
            options.Password.RequiredLength = 8;
            options.Password.RequiredUniqueChars = 0;

            // to make the username accept any character 
           // options.User.AllowedUserNameCharacters = null!;


            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;


            options.SignIn.RequireConfirmedEmail = true;
            options.SignIn.RequireConfirmedPhoneNumber = false;
            options.SignIn.RequireConfirmedAccount = false;

            options.User.RequireUniqueEmail = true;
        });
        return services;
    }

    private static IServiceCollection AddMapsterConfig(this IServiceCollection services)
    {
        var mappingConfig = TypeAdapterConfig.GlobalSettings;
        mappingConfig.Scan(Assembly.GetExecutingAssembly());

        services.AddSingleton<IMapper>(implementationInstance: new Mapper(mappingConfig));

        return services;
    }

    private static IServiceCollection AddSwaggerServices(this IServiceCollection services)
    {
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        // Configure Swagger

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Education Platform API",
                Version = "v1",
                Description = "API for Education Platform Management"
            });
            options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Please add your token",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                BearerFormat = "JWT",
                Scheme = JwtBearerDefaults.AuthenticationScheme
            });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                      {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Id = JwtBearerDefaults.AuthenticationScheme,
                                    Type = ReferenceType.SecurityScheme
                                }
                            },
                            Array.Empty<string>()
                      }
                });

            var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

        });

        return services;
    }


    private static IServiceCollection AddBackgroundJobsConfig(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection")));

        services.AddHangfireServer();

        return services;
    }


    private static IServiceCollection AddFluentValidationConfig(this IServiceCollection services)
    {
        services
          //  .AddFluentValidationAutoValidation()
            .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
     //   services.AddFluentValidationAutoValidation();

        return services;
    }

}

