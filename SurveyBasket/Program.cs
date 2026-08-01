using HangfireBasicAuthenticationFilter;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Scalar.AspNetCore;
using Serilog;
using SurveyBasket;
using SurveyBasket.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
#region cacheing

//1) first way to do cacheing
//builder.Services.AddResponseCaching();

//2) 2-th way to do cacheing

//builder.Services.AddOutputCache(options =>
//{
//    options.AddPolicy("Polls", x => x.Cache()
//    .Expire(TimeSpan.FromSeconds(120))
//    .Tag("availableQuestions")
//    );
//});

//3) 3-th way to do cacheing
//builder.Services.AddMemoryCache();

//4) 4-th way to do cacheing
//builder.Services.AddDistributedMemoryCache();

#endregion

builder.Services.AddDependencies(builder.Configuration);

//builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
//.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Host.UseSerilog((context, configuration) =>
{
    //configuration
    //    .MinimumLevel.Information()
    //    .WriteTo.Console();
    configuration.ReadFrom.Configuration(context.Configuration);
}
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.Use((context, next) =>
    //{
    //    if (context.Request.Path.StartsWithSegments("/openapi") ||
    //        context.Request.Path.StartsWithSegments("/swagger"))
    //    {
    //        context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
    //        context.Response.Headers["Pragma"] = "no-cache";
    //        context.Response.Headers["Expires"] = "0";
    //    }
    //    return next();
    //});
    //app.MapOpenApi();

    //app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));
    //==============

    //app.MapScalarApiReference();

    //==============
    //Swashbuckle.AspNetCore
    //app.UseSwagger();
    //app.UseSwaggerUI(options =>
    //    {
    //        var descriptions = app.DescribeApiVersions();
    //        foreach (var description in descriptions)
    //        {
    //            options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
    //        }
    //    }
    //);

    //==============
    app.MapOpenApi();
    //.RequireAuthorization(policyNames:"ApiAdminPolicy"); 
    //app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));
    app.MapScalarApiReference(options =>
    {
        options.AddPreferredSecuritySchemes("Bearer");
    });
}




app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseHangfireDashboard("/jobs", new DashboardOptions
{
    Authorization =
    [
        new HangfireCustomBasicAuthenticationFilter
        {
            User = app.Configuration.GetValue<string>("HangfireSettings:Username"),
            Pass = app.Configuration.GetValue<string>("HangfireSettings:Password")
        }
    ],
    DashboardTitle = "Survey Basket Dashboard",
    //IsReadOnlyFunc = (DashboardContext conext) => true
});

var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
using var scope = scopeFactory.CreateScope();
var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

RecurringJob.AddOrUpdate("SendNewPollsNotification", () => notificationService.SendNewPollsNotification(null), Cron.Daily);


//app.UseCors("AllowAll");
app.UseCors();
//app.UseMiddleware<ApiKeyMiddleware>();

app.UseAuthorization();

//app.UseResponseCaching();
//app.UseOutputCache();

//app.MapIdentityApi<ApplicationUser>();

//app.UseStaticFiles();
app.MapControllers();

//app.UseMiddleware<ExceptionHandlingMiddleware>();
//app.UseExceptionHandlingMiddleware();
app.UseExceptionHandler();
app.UseRateLimiter();

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
//app.MapHealthChecks("health-check-api", new HealthCheckOptions
//{
//    Predicate = x => x.Tags.Contains("api"),
//    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
//});
app.Run();

/*
public class HangfireSettings
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
=======================
    builder.Services.Configure<HangfireSettings>(
    builder.Configuration.GetSection("HangfireSettings"));
======================
 var hangfireSettings = app.Services
    .GetRequiredService<IOptions<HangfireSettings>>()
    .Value;
======================
            User = hangfireSettings.Username,
            Pass = hangfireSettings.Password 


Controller
public IActionResult Test()
{
    var origin = HttpContext.Request.Headers.Origin;
    return Ok(origin);
}
--------------
Middleware
    public async Task InvokeAsync(HttpContext context)
    {
        var origin = context.Request.Headers["Origin"];
        await _next(context);
    }

*/