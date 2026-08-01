using SurveyBasket.Contracts.Votes;

namespace SurveyBasket.Services;

public class VoteService(ApplicationDbContext context) : IVoteService
{
    private readonly ApplicationDbContext _context = context;

    //public async Task<Result> AddAsync(int pollId, string userId, VoteRequest request, CancellationToken cancellationToken = default)
    //{
    //    var hasVote = await _context.Votes.AnyAsync(x => x.PollId == pollId && x.UserId == userId, cancellationToken);

    //    if (hasVote)
    //        return Result.Failure(VoteErrors.DuplicatedVote);

    //    var pollIsExists = await _context.Polls.AnyAsync(x => x.Id == pollId && x.IsPublished && x.StartsAt <= DateOnly.FromDateTime(DateTime.UtcNow) && x.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow), cancellationToken);

    //    if (!pollIsExists)
    //        return Result.Failure(PollErrors.PollNotFound);

    //    var availableQuestions = await _context.Questions
    //        .Where(x => x.PollId == pollId && x.IsActive)
    //        .Select(x => x.Id)
    //        .ToListAsync(cancellationToken);

    //    if (!request.Answers.Select(x => x.QuestionId).SequenceEqual(availableQuestions))
    //        return Result.Failure(VoteErrors.InvalidQuestions);

    //    var vote = new Vote
    //    {
    //        PollId = pollId,
    //        UserId = userId,
    //        VoteAnswers = request.Answers.Adapt<IEnumerable<VoteAnswer>>().ToList()
    //    };

    //    await _context.AddAsync(vote, cancellationToken);
    //    await _context.SaveChangesAsync(cancellationToken);

    //    return Result.Success();
    //}

    public async Task<Result> AddAsync(int pollId, string userId, VoteRequest request, CancellationToken cancellationToken = default)
    {

        var hasVote = await _context.Votes.AnyAsync(x => x.PollId == pollId && x.UserId == userId, cancellationToken);

        if (hasVote)
            return Result.Failure(VoteErrors.DuplicatedVote);

        var pollIsExists = await _context.Polls.AnyAsync(x => x.Id == pollId && x.IsPublished && x.StartsAt <= DateOnly.FromDateTime(DateTime.UtcNow) && x.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow), cancellationToken);

        if (!pollIsExists)
            return Result.Failure(PollErrors.PollNotFound);

        //var availableQuestions = await _context.Questions
        //    .Where(x => x.PollId == pollId && x.IsActive)
        //    .Select(x => x.Id)
        //    .ToListAsync(cancellationToken);

        //if(!request.Answers.Select(x => x.QuestionId).SequenceEqual(availableQuestions))
        //    return Result.Failure(VoteErrors.InvalidQuestions);


        // Poll الأسئلة النشطة في الـ 
        var availableQuestionIds = await _context.Questions
            .Where(q => q.PollId == pollId && q.IsActive)
            .Select(q => q.Id)
            .ToListAsync(cancellationToken);

        var requestQuestionIds = request.Answers
            .Select(a => a.QuestionId)
            .ToList();

        //  التحقق من تكرار السؤال
        var hasDuplicatedQuestions = requestQuestionIds
            .GroupBy(id => id)
            .Any(g => g.Count() > 1);

        if (hasDuplicatedQuestions)
            return Result.Failure(VoteErrors.DuplicatedQuestions);

        //  التحقق من جميع الأسئلة موجودة
        if (requestQuestionIds.Count != availableQuestionIds.Count ||
            !availableQuestionIds.All(id => requestQuestionIds.Contains(id)))
        {
            return Result.Failure(VoteErrors.InvalidQuestions);
        }

        #region (very fast way) AnswerIds التحقق من صحة 

        // فحص تكرار الإجابات (اختياري لكن موصى به)
        var duplicatedAnswerIds = request.Answers
            .GroupBy(a => a.AnswerId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicatedAnswerIds.Any())
        {
            return Result.Failure(VoteErrors.DuplicatedAnswers);
        }


        // 1. جمع الـ AnswerIds المطلوبة (مع Distinct عشان نتعامل مع التكرار)
        var requestedAnswerIds = request.Answers
            .Select(a => a.AnswerId)
            .Distinct()
            .ToList();

        // 2. استعلام واحد يجيب كل البيانات اللي نحتاجها
        var validAnswers = await _context.Answers
            .Where(a =>
                a.IsActive &&
                a.Question.PollId == pollId &&
                requestedAnswerIds.Contains(a.Id))
            .Select(a => new
            {
                Id = a.Id,
                QuestionId = a.QuestionId
            })
            .ToListAsync(cancellationToken);

        // 3. تحويلها لـ lookup سريع (Dictionary أو HashSet)
        var validAnswerLookup = validAnswers
            .ToDictionary(x => x.Id, x => x.QuestionId);

        // 4. التحقق من وجود كل الإجابات المطلوبة
        var missingAnswerIds = requestedAnswerIds
            .Except(validAnswerLookup.Keys)
            .ToList();

        if (missingAnswerIds.Any())
        {
            // ممكن ترجع تفاصيل أكثر إذا أردت
            return Result.Failure(VoteErrors.InvalidAnswers);
        }

        // 5. التحقق من صحة الـ pairing (سؤال ↔ إجابة)
        foreach (var submitted in request.Answers)
        {
            if (!validAnswerLookup.TryGetValue(submitted.AnswerId, out var actualQuestionId) ||
                actualQuestionId != submitted.QuestionId)
            {
                return Result.Failure(VoteErrors.AnswerNotInQuestion);
            }
        }
        #endregion
        #region (fast way but not like above) AnswerIds التحقق من صحة 
        //var requestedAnswerIds = request.Answers.Select(a => a.AnswerId).Distinct().ToList();

        //var validPairs = await _context.Answers
        //    .Where(a => a.IsActive && a.Question.PollId == pollId && requestedAnswerIds.Contains(a.Id))
        //    .Select(a => new { a.Id, a.QuestionId })
        //    .ToListAsync(cancellationToken);

        //var validIds = validPairs.Select(p => p.Id).ToHashSet();

        //// 1. هل كل الإجابات موجودة؟
        //if (requestedAnswerIds.Any(id => !validIds.Contains(id)))
        //    return Result.Failure(VoteErrors.InvalidAnswers);

        //// 2. هل الـ pairing صحيح؟
        //foreach (var ans in request.Answers)
        //{
        //    var match = validPairs.FirstOrDefault(p => p.Id == ans.AnswerId);
        //    if (match == null || match.QuestionId != ans.QuestionId)
        //        return Result.Failure(VoteErrors.AnswerNotInQuestion);
        //}
        #endregion

        var vote = new Vote
        {
            PollId = pollId,
            UserId = userId,
            VoteAnswers = request.Answers.Adapt<IEnumerable<VoteAnswer>>().ToList()
            /*
             ,
            VoteAnswers = request.Answers
            .Select(a => new VoteAnswer
            {
                QuestionId = a.QuestionId,
                AnswerId = a.AnswerId
            })
            .ToList()
             */
        };

        await _context.AddAsync(vote, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}