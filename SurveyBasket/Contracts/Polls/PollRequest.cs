namespace SurveyBasket.Contracts.Polls;

//public record CreatePollRequest
//{
//    public string Title { get; set; } = string.Empty;
//    public string Description { get; set; } = string.Empty;
//}

public record PollRequest(
//[Required(ErrorMessage ="required field")]
string Title,
string Summary,
DateOnly StartsAt,
DateOnly EndsAt);
