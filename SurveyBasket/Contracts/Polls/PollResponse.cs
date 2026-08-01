namespace SurveyBasket.Contracts.Polls;

//public class PollResponse
//{
//    public int Id { get; set; }
//    public string Title { get; set; } = string.Empty;
//    public string Description { get; set; } = string.Empty;
//}

public record PollResponse(
int Id,
string Title,
string Summary,
bool IsPublished,
DateOnly StartsAt,
DateOnly EndsAt);

public record PollResponseV2(
    int Id,
    string Title,
    string Summary,
    DateOnly StartsAt,
    DateOnly EndsAt
);