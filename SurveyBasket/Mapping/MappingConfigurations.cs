using SurveyBasket.Contracts.Questions;
using SurveyBasket.Contracts.Users;

namespace SurveyBasket.Mapping;

public class MappingConfigurations : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        //config.NewConfig<Poll, PollResponse>()
        //    .Map(dest => dest.Notes, src => src.Description);





        //config.NewConfig<Student, StudentResponse>()
        //    .Map(dest => dest.FullName, src => $"{src.FirstName} {src.MiddleName} {src.LastName}")
        //    .Map(dest => dest.Age, src => DateTime.Now.Year - src.DateOfBirth!.Value.Year,
        //        srcCond => srcCond.DateOfBirth.HasValue)
        //    .Map(dest => dest.DepartmentName, src => src.Department.Name)
        //    .Ignore(dest => dest.DepartmentName);    //[AdaptIgnore] // to ignore specific property in model

        //config.NewConfig<Student, StudentResponse>().TwoWays();

        //config.NewConfig<QuestionRequest, Question>()
        //    .Ignore(nameof(Question.Answers));


        config.NewConfig<QuestionRequest, Question>()
           .Map(dest => dest.Answers, src => src.Answers.Select(answer => new Answer { Content = answer }));

        config.NewConfig<RegisterRequest, ApplicationUser>()
           .Map(dest => dest.UserName, src => src.Email);

        config.NewConfig<(ApplicationUser user, IList<string> roles), UserResponse>()
             .Map(dest => dest, src => src.user)
             .Map(dest => dest.Roles, src => src.roles);

        config.NewConfig<CreateUserRequest, ApplicationUser>()
            .Map(dest => dest.UserName, src => src.Email)
            .Map(dest => dest.EmailConfirmed, src => true);

        config.NewConfig<UpdateUserRequest, ApplicationUser>()
            .Map(dest => dest.UserName, src => src.Email)
            .Map(dest => dest.NormalizedUserName, src => src.Email.ToUpper());
    }
}
