namespace SurveyBasket.Errors;

//public static class VoteErrors
//{
//    public static readonly Error InvalidQuestions =
//        new("Vote.InvalidQuestions", "Invalid questions", StatusCodes.Status400BadRequest);

//    public static readonly Error DuplicatedVote =
//        new("Vote.DuplicatedVote", "This user already voted before for this poll", StatusCodes.Status409Conflict);
//}
public record VoteErrors
{
    public static readonly Error InvalidQuestions =
        new(
            "Vote.InvalidQuestions",
            "One or more questions are invalid or missing",
            StatusCodes.Status400BadRequest
        );

    public static readonly Error DuplicatedQuestions =
        new(
            "Vote.DuplicatedQuestions",
            "You cannot answer the same question more than once",
            StatusCodes.Status400BadRequest
        );

    public static readonly Error InvalidAnswers =
    new(
        "Vote.AnswerNotFound",
        "One or more selected answers do not exist or do not belong to this poll",
        StatusCodes.Status400BadRequest
    );

    public static readonly Error DuplicatedAnswers =
        new(
            "Vote.DuplicatedAnswers",
            "The same answer cannot be selected for more than one question",
            StatusCodes.Status400BadRequest
        );


    public static readonly Error AnswerNotInQuestion =
        new(
            "Vote.AnswerNotInQuestion",
            "One or more answers do not belong to their specified question",
            StatusCodes.Status400BadRequest
        );

    public static readonly Error DuplicatedVote =
        new(
            "Vote.DuplicatedVote",
            "This user has already voted in this poll",
            StatusCodes.Status409Conflict
        );
}
