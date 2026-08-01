using Asp.Versioning.ApiExplorer;
using FluentValidation.AspNetCore;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.IdentityModel.Tokens;
using SurveyBasket.Health;
using SurveyBasket.OpenApiTransformers;
using SurveyBasket.Settings;
//using SurveyBasket.Swagger;
//using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using System.Text;
using System.Threading.RateLimiting;

namespace SurveyBasket;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public  IServiceCollection AddDependencies(
        IConfiguration configuration)
    {
        services.AddControllers();

        //#pragma warning disable EXTEX0018
        services.AddHybridCache();
        //#pragma warning restore EXTEX0018

        ///services.AddCors(options =>
        ///    options.AddPolicy("AllowAll", builder =>
        ///        builder
        ///            .AllowAnyOrigin()
        ///            .AllowAnyMethod()
        ///            .AllowAnyHeader()
        ///    )
        ///);

        ///services.AddCors(options =>
        ///    options.AddPolicy("MyPolicy1", builder =>
        ///        builder
        ///            .AllowAnyMethod()
        ///            .AllowAnyHeader()
        ///            .WithOrigins("http://localhost:7153") //xyz.com
        ///      )
        ///);
        ///services.AddCors(options =>
        ///    options.AddPolicy("MyPolicy2", builder =>
        ///        builder
        ///            .AllowAnyMethod()
        ///            .AllowAnyHeader()
        ///            .WithOrigins("abc.com")
        ///      )
        ///);
        services.AddCors(options =>
             options.AddDefaultPolicy(builder =>
                 builder
                     .AllowAnyMethod()
                     .AllowAnyHeader()
                     .WithOrigins(configuration.GetSection("AllowedOrigins").Get<string[]>()!)
             )
        );

        //Add Authentication
        services.AddAuthConfig(configuration);

        //Add DbContext[Database Connection]
        var connectionString = configuration.GetConnectionString(name: "DefaultConnection") ??
            throw new InvalidOperationException(message: "Connection string 'DefaultConnection' not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
           options.UseSqlServer(connectionString));

        //Add Mapster , FluentValidation
        services
            .AddMapsterConfig()
            .AddFluentValidationConfig();


        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmailSender, EmailService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IPollService, PollService>();
        services.AddScoped<IQuestionService, QuestionService>();
        services.AddScoped<IVoteService, VoteService>();
        services.AddScoped<IResultService, ResultService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserService, UserService>();
        //services.AddScoped<ICacheService, CacheService>();

        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        //Add Background Jobs
        services.AddBackgroundJobsConfig(configuration);
        
        services.AddHttpContextAccessor();

        //services.Configure<MailSettings>(configuration.GetSection(nameof(MailSettings)));
        services.AddOptions<MailSettings>()
            .BindConfiguration(nameof(MailSettings))
            .ValidateDataAnnotations()
            .ValidateOnStart();


            /*
            package to add health check for database:  Microsoft.Extensions.Diagnostics.HealthChecks
            ---------
            services. AddHealthChecks()
                .AddDbContextCheck<ApplicationDbContext>(name: "database");
             */
        services.AddHealthChecks()
            .AddSqlServer(name: "database", connectionString: connectionString!)
            .AddHangfire(options => { options.MinimumAvailableServers = 1; })
            .AddCheck<MailProviderHealthCheck>(name: "mail service");
        //AspNetCore.HealthChecks.Uris 
        //.AddUrlGroup(name: "googleApi", uri: new Uri( uriString: "https://www.google.com"), tags: ["api"], httpMethod:Get);
        //.AddUrlGroup(name: "metaApi", uri: new Uri( uriString: "https: //www. facebook.com"), tags: ["api"]);


        //Add Rate Limiting
        services.AddRateLimitingConfig();

        //Add Api Versioning
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new ApiVersion(1);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;

            options.ApiVersionReader = new HeaderApiVersionReader("x-api-version");
            //options.ApiVersionReader = new UrlSegmentApiVersionReader();
            //options.ApiVersionReader = new QueryStringApiVersionReader("api-version");
            //options.ApiVersionReader = new MediaTypeApiVersionReader("x-api-version");

            //options.ApiVersionReader = ApiVersionReader.Combine(
            //    new UrlSegmentApiVersionReader(),
            //    new HeaderApiVersionReader());
        })
      .AddApiExplorer(options =>
      {
          options.GroupNameFormat = "'v'V";
          options.SubstituteApiVersionInUrl = true;
      });

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        services
            .AddEndpointsApiExplorer()
            .AddOpenApiServices();


        //.AddOpenApi( options =>
        //{
        //    //options.AddDocumentTransformer((document, context, cancellationToken) =>
        //    //{
        //    //    document.Info = new()
        //    //    {
        //    //        Title = "Checkout API",
        //    //        Version = "v1",
        //    //        Description = "API for processing checkouts from cart."
        //    //    };
        //    //    return Task.CompletedTask;
        //    //});
        //    //================
        //    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        //});

        //services.AddSwaggerServices();

        return services;
    }
    //private  IServiceCollection AddSwaggerServices(this IServiceCollection services)
    //{
    //    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    //    services.AddEndpointsApiExplorer();
    //    services.AddSwaggerGen(options =>
    //    {
    //        //options.SwaggerDoc("v1", new OpenApiInfo
    //        //{
    //        //    Version = "v1",
    //        //    Title = "ToDo API",
    //        //    Description = "An ASP.NET Core Web API for managing ToDo items",
    //        //    TermsOfService = new Uri("https://example.com/terms"),
    //        //    Contact = new OpenApiContact
    //        //    {
    //        //        Name = "Example Contact",
    //        //        Url = new Uri("https://example.com/contact")
    //        //    },
    //        //    License = new OpenApiLicense
    //        //    {
    //        //        Name = "Example License",
    //        //        Url = new Uri("https://example.com/license")
    //        //    }
    //        //});

    //        var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    //        options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

    //        options.OperationFilter<SwaggerDefaultValues>();
    //    });

    //    services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();

    //    return services;
    //}
    private  IServiceCollection AddOpenApiServices()
    {
        var serviceProvider = services.BuildServiceProvider();
        var apiVersionDescriptionProvider = serviceProvider.GetRequiredService<IApiVersionDescriptionProvider>();

        foreach (var description in apiVersionDescriptionProvider.ApiVersionDescriptions)
        {
            services.AddOpenApi(description.GroupName, options =>
            {
                options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();

                options.AddDocumentTransformer(new ApiVersioningTransformer(description));

                options.AddOperationTransformer<DefaultValuesOperationTransformer>();
            });
        }

        return services;
    }
    private IServiceCollection AddMapsterConfig()
        {
            var mappingConfig = TypeAdapterConfig.GlobalSettings;
            mappingConfig.Scan(Assembly.GetExecutingAssembly());

            services.AddSingleton<IMapper>(new Mapper(mappingConfig));

            return services;
        }
    private IServiceCollection AddFluentValidationConfig()
        {
            //builder.Services.AddScoped<IValidator<CreatePollRequest>, CreatePollRequestValidator>();
            services
                .AddFluentValidationAutoValidation()
                .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            return services;
        }
    private  IServiceCollection AddAuthConfig(IConfiguration configuration)
    {
        services.AddIdentity<ApplicationUser, ApplicationRole>()
          .AddEntityFrameworkStores<ApplicationDbContext>()
          .AddDefaultTokenProviders();

        services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

        services.AddSingleton<IJwtProvider, JwtProvider>();

        //services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var jwtSettings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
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
                ValidAudience = jwtSettings?.Audience
            };
        });

        services.Configure<IdentityOptions>(options =>
        {
            options.Password.RequiredLength = 8;
            //options.Password.RequireNonAlphanumeric = false;
            options.SignIn.RequireConfirmedEmail = true;
            options.User.RequireUniqueEmail = true;
        });

        // Add authorization policies => use it if you want openApi in production with role-based access control
        //services.AddAuthorization(o =>
        //{
        //    o.AddPolicy(name: "ApiAdminPolicy", b => b.RequireRole(DefaultRoles.Admin));
        //});
        return services;
    }
    private  IServiceCollection AddBackgroundJobsConfig(IConfiguration configuration)
    {
        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnection")));

        services.AddHangfireServer();

        return services;
    }
    private  IServiceCollection AddRateLimitingConfig()
    {
        services.AddRateLimiter(rateLimiterOptions =>
        {
            rateLimiterOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            rateLimiterOptions.AddPolicy(RateLimiters.IpLimiter, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString(),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 2,
                        Window = TimeSpan.FromSeconds(20)
                    }
                )
            );

            rateLimiterOptions.AddPolicy(RateLimiters.UserLimiter, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.User.GetUserId(),  //partitionkey: httpContext.User.Identity?.Name?.ToString(),
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 2,
                        Window = TimeSpan.FromSeconds(20)
                    }
                )
            );

            rateLimiterOptions.AddConcurrencyLimiter(RateLimiters.Concurrency, options =>
            {
                options.PermitLimit = 1000;
                options.QueueLimit = 100;
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            });

            //rateLimiterOptions.AddTokenBucketLimiter("token", options =>
            //{
            //    options.TokenLimit = 2;
            //    options.QueueLimit = 1;
            //    options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            //    options.ReplenishmentPeriod = TimeSpan.FromSeconds(30);
            //    options.TokensPerPeriod = 2;
            //    options.AutoReplenishment = true;
            //});

            //rateLimiterOptions.AddFixedWindowLimiter("fixed", options =>
            //{
            //    options.PermitLimit = 2;
            //    options.Window = TimeSpan.FromSeconds(20);
            //    options.QueueLimit = 1;
            //    options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            //});

            //rateLimiterOptions.AddSlidingWindowLimiter("sliding", options =>
            //{
            //    options.PermitLimit = 2;
            //    options.Window = TimeSpan.FromSeconds(20);
            //    options.SegmentsPerWindow = 2;
            //    options.QueueLimit = 1;
            //    options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            //});
        });

        return services;
    }

    }
}