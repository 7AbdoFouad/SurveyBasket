
//✅✅✅✅✅Custom Validation Attribute

///using System.ComponentModel.DataAnnotations;
///namespace SurveyBasket.ValidationAttributes;
///
///[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property/*| AttributeTargets.All*/)]
///public class MinAgeAttribute(int minAge) : ValidationAttribute
///{
///    private readonly int _minAge = minAge;
///
///protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
///    {
///        if (value is not null)
///        {
///            var date = (DateTime)value;
///            if (DateTime.Today < date.AddYears(_minAge))
///              return new ValidationResult($"Invalid {validationContext.DisplayName}, Age should be {_minAge} years old");
///        }
///        return ValidationResult.Success;
///    }
///}
///================================================================================
//namespace SurveyBasket.Models;

//public class Student
//{
//    public int Id { get; set; }
//    public string FirstName { get; set; } = string.Empty;
//    public string MiddleName { get; set; } = string.Empty;
//    public string LastName { get; set; } = string.Empty;
//    [MinAge(18) , Display (Name = "Date Of Birth")]
//    public DateTime? DateOfBirth { get; set; }
//    public Department Department { get; set; } = default!
//}

//public class Department
//{
//    public int Id { get; set; }
//    public string Name { get; set; } = string.Empty;
//    public string DepartmentName { get; set; } = string.Empty;
//}

//namespace SurveyBasket.Models;
//public class StudentResponse
//{
//    public int Id { get; set; }
//    public string FullName { get; set; } = string.Empty;
//    public int? Age { get; set; }
//}

//================================================================================

//[HttpPost(template: "test")]
//public IActionResult Test([FromBody] Student request)
//{
//return Ok("Value accepted");
//}



//[HttpGet( "test")]
//public IActionResult Test()
//{
//    var student = new Student
//    {
//        Id = 1,
//        FirstName = "Muhammad",
//        MiddleName = "Ali",
//        LastName = "ElHelaly",
//        DateOfBirth = new DateTime(year: 1999, month: 1, day: 1),
//        Department = new Department
//        {
//            Id = 1,
//            Name = "Test"
//        }
//    };
//    var response = student.Adapt<StudentResponse>();
//    return Ok(response);
//}


//namespace SurveyBasket.Contracts.Validations;
//public class StudentValidator : AbstractValidator<Student>
//{
//    public StudentValidator()
//    {
//        RuleFor(x => x.Date0fBirth)
//        //.Must(x => DateTime.Today > x!.Value.AddYears(18))
//        .Must(BeMoreThan18Years)
//        .When(x => x.Date0fBirth.HasValue)
//        .WithMessage("{PropertyName} is invalid, age should be 18 years at least");
//    }
//    private bool BeMoreThan18Years(DateTime? dateOfBirth)
//    {
//        return DateTime.Today > dateOfBirth!.Value.AddYears(18);
//    }
//}




//******************************************************************************
//******************************************************************************
//******************************************************************************
//✅✅✅✅✅Manual Mapping Using Extension Methods

///namespace SurveyBasket.Mapping;
///public static class ContractMapping
///{
///public static PollResponse MapToPollResponse(this Poll poll)
///{
///    return new()
///    {
///        Id = poll.Id,
///        Title = poll.Title,
///        Description = poll.Description
///    };
///}
///
///public static PollResponse MapToResponse(this Poll poll)
///{
///    return new PollResponse(
///        poll.Id,
///        poll.Title,
///        poll.Description
///    );
///}
///
///
///public static Poll MapToPoll(this CreatePollRequest request)
///{
///    return new()
///    {
///        Title = request.Title,
///        Description = request.Description
///    };
///}
///
///
///public static IEnumerable<PollResponse> MapToResponse(this IEnumerable<Poll> polls)
///{
///    return polls.Select(MapToResponse);
///}

//******************************************************************************
//******************************************************************************
//******************************************************************************
//✅✅✅✅✅Manual Mapping (Using Implicit Conversion)


///public static implicit operator Poll(CreatePollRequest request)
///{
///    return new()
///    {
///        Title = request.Title,
///        Description = request.Description
///    };
///}
///public static implicit operator PollResponse(Poll poll)
///{
///    return new PollResponse()
///    {
///        Id = poll.Id,
///        Title = poll.Title,
///    };
///}
///PollResponse response = poll;

//******************************************************************************
//******************************************************************************
//******************************************************************************
//✅✅✅✅✅Manual Mapping (Using Explicit Conversion)

///public static explicit operator Poll(CreatePollRequest request)
///{
///    return new()
///    {
///        Title = request.Title,
///        Description = request.Description
///    };
///}
///public static explicit operator PollResponse(Poll poll)
///{
///    return new PollResponse()
///    {
///        Id = poll.Id,
///        Title = poll.Title,
///    };
///}
///PollResponse response = (PollResponse)poll;


//public class UserStatusFixJob : BackgroundService
//{
//    private readonly IServiceScopeFactory _scopeFactory;

//    public UserStatusFixJob(IServiceScopeFactory scopeFactory)
//    {
//        _scopeFactory = scopeFactory;
//    }

//    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//    {
//        using var scope = _scopeFactory.CreateScope();

//        var service = scope.ServiceProvider
//            .GetRequiredService<IUserStatusFixService>();

//        await service.FixAsync(stoppingToken);
//    }
//}
//services.AddScoped<IUserStatusFixService, UserStatusFixService>();

//services.AddHostedService<UserStatusFixJob>();
