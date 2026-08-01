using Microsoft.Extensions.Caching.Hybrid;
using SurveyBasket.Contracts.Questions;
using System.Linq.Dynamic.Core;

namespace SurveyBasket.Services;

public class QuestionService(ApplicationDbContext context
     //,IOutputCacheStore outputCacheStore
     //, IMemoryCache memoryCache
     //, ICacheService cacheService
     , HybridCache hybridCache
     , ILogger<QuestionService> logger
    ) : IQuestionService
{
    private readonly ApplicationDbContext _context = context;


    //private readonly IOutputCacheStore _outputCacheStore = outputCacheStore;
    //private readonly IMemoryCache _memoryCache = memoryCache;
    //private readonly ICacheService _cacheService = cacheService;
    private readonly HybridCache _hybridCache = hybridCache;
    private readonly ILogger<QuestionService> _logger = logger;


    private const string _cachePrefix = "availableQuestions";
    /*   // before using Pagination and Searching and filtering
      public async Task<Result<IEnumerable<QuestionResponse>>> GetAllAsync(int pollId, CancellationToken cancellationToken = default)
      {
          var pollIsExists = await _context.Polls.AnyAsync(x => x.Id == pollId, cancellationToken: cancellationToken);

          if (!pollIsExists)
              return Result.Failure<IEnumerable<QuestionResponse>>(PollErrors.PollNotFound);

          var questions = await _context.Questions
              .Where(x => x.PollId == pollId)
              .Include(x => x.Answers)
              //.Select(q => new QuestionResponse(
              //    q.Id,
              //    q.Content,
              //    q.Answers.Select(a => new AnswerResponse(a.Id, a.Content))
              //))
              .ProjectToType<QuestionResponse>()
              .AsNoTracking()
              .ToListAsync(cancellationToken);

          //var dtos = questions.Adapt<IEnumerable<QuestionResponse>>();
          //return Result.Success(dtos);

          return Result.Success<IEnumerable<QuestionResponse>>(questions);
      }
      */
    public async Task<Result<PaginatedList<QuestionResponse>>> GetAllAsync(int pollId, RequestFilters filters, CancellationToken cancellationToken = default)
    {
        var pollIsExists = await _context.Polls.AnyAsync(x => x.Id == pollId, cancellationToken: cancellationToken);

        if (!pollIsExists)
            return Result.Failure<PaginatedList<QuestionResponse>>(PollErrors.PollNotFound);

        var query = _context.Questions
            .Where(x => x.PollId == pollId);

        if (!string.IsNullOrEmpty(filters.SearchValue))
        {
            query = query.Where(x => x.Content.Contains(filters.SearchValue));
        }

        if (!string.IsNullOrEmpty(filters.SortColumn))
        {
            query = query.OrderBy($"{filters.SortColumn} {filters.SortDirection}");
        }

        var source = query
                        .Include(x => x.Answers)
                        .ProjectToType<QuestionResponse>()
                        .AsNoTracking();

        var questions = await PaginatedList<QuestionResponse>.CreateAsync(source, filters.PageNumber, filters.PageSize, cancellationToken);

        return Result.Success(questions);
    }
    public async Task<Result<IEnumerable<QuestionResponse>>> GetAvailableAsync(int pollId, string userId, CancellationToken cancellationToken = default)
    {
        var hasVote = await _context.Votes.AnyAsync(x => x.PollId == pollId && x.UserId == userId, cancellationToken);

        if (hasVote)
            return Result.Failure<IEnumerable<QuestionResponse>>(VoteErrors.DuplicatedVote);

        var pollIsExists = await _context.Polls.AnyAsync(x => x.Id == pollId && x.IsPublished && x.StartsAt <= DateOnly.FromDateTime(DateTime.UtcNow) && x.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow), cancellationToken);

        if (!pollIsExists)
            return Result.Failure<IEnumerable<QuestionResponse>>(PollErrors.PollNotFound);

        #region Memory Cache
        //var cacheKey = $"{_cachePrefix}-{pollId}";

        //var questions = await _memoryCache.GetOrCreateAsync(
        //cacheKey,
        //cacheEntry =>
        //{
        //    cacheEntry.SlidingExpiration = TimeSpan.FromMinutes(5);

        //    return _context.Questions
        //    .Where(x => x.PollId == pollId && x.IsActive)
        //    .Include(x => x.Answers)
        //    .Select(q => new QuestionResponse(
        //    q.Id,
        //    q.Content,
        //    q.Answers.Where(a => a.IsActive).Select(a => new Contracts.Answers.AnswerResponse(a.Id, a.Content))
        //    ))
        //    .AsNoTracking()
        //    .ToListAsync(cancellationToken);
        //}
        //); 
        #endregion
        #region Distributed Cache
        //var cacheKey = $"{_cachePrefix}-{pollId}";

        //var cachedQuestions = await _cacheService.GetAsync<IEnumerable<QuestionResponse>>(cacheKey, cancellationToken);

        //IEnumerable<QuestionResponse> questions = [];

        //if (cachedQuestions is null)
        //{
        //    _logger.LogInformation("Select questions from database");
        //    questions = await _context.Questions
        //    .Where(x => x.PollId == pollId && x.IsActive)
        //    .Include(x => x.Answers)
        //    .Select(q => new QuestionResponse(
        //    q.Id,
        //    q.Content,
        //    q.Answers.Where(a => a.IsActive).Select(a => new Contracts.Answers.AnswerResponse(a.Id, a.Content))
        //    ))
        //    .AsNoTracking()
        //    .ToListAsync(cancellationToken);

        //    await _cacheService.SetAsync(cacheKey, questions, cancellationToken);
        //}
        //else
        //{
        //    _logger.LogInformation("Get questions from cache");
        //    questions = cachedQuestions;
        //}
        #endregion
        #region Hybrid Cache
        var cacheKey = $"{_cachePrefix}-{pollId}";

        var questions = await _hybridCache.GetOrCreateAsync<IEnumerable<QuestionResponse>>(
            cacheKey,
            async cacheEntry => await _context.Questions
                .Where(x => x.PollId == pollId && x.IsActive)
                .Include(x => x.Answers)
                .Select(q => new QuestionResponse(
                    q.Id,
                    q.Content,
                    q.Answers.Where(a => a.IsActive).Select(a => new Contracts.Answers.AnswerResponse(a.Id, a.Content))
                ))
                .AsNoTracking()
                .ToListAsync(cancellationToken)
            //,new HybridCacheEntryOptions
            //{
            //    Expiration = TimeSpan.FromMinutes(30)
            //}
        );

        return Result.Success(questions!);
        #endregion


        ///var questions = await _context.Questions
        ///    .Where(x => x.PollId == pollId && x.IsActive)
        ///    .Include(x => x.Answers)
        ///    .Select(q => new QuestionResponse(
        ///        q.Id,
        ///        q.Content,
        ///        q.Answers.Where(a => a.IsActive).Select(a => new Contracts.Answers.AnswerResponse(a.Id, a.Content))
        ///    ))
        ///    .AsNoTracking()
        ///    .ToListAsync(cancellationToken);
        ///return Result.Success<IEnumerable<QuestionResponse>>(questions);
    }

    public async Task<Result<QuestionResponse>> GetAsync(int pollId, int id, CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions
            .Where(x => x.PollId == pollId && x.Id == id)
            .Include(x => x.Answers)
            //.Select(q => new QuestionResponse(
            //    q.Id,
            //    q.Content,
            //    q.Answers.Select(a => new AnswerResponse(a.Id, a.Content))
            //))
            .ProjectToType<QuestionResponse>()
            .AsNoTracking()
            .SingleOrDefaultAsync(cancellationToken);

        if (question is null)
            return Result.Failure<QuestionResponse>(QuestionErrors.QuestionNotFound);

        return Result.Success(question);
    }

    public async Task<Result<QuestionResponse>> AddAsync(int pollId, QuestionRequest request, CancellationToken cancellationToken = default)
    {
        var pollIsExists = await _context.Polls.AnyAsync(x => x.Id == pollId, cancellationToken: cancellationToken);

        if (!pollIsExists)
            return Result.Failure<QuestionResponse>(PollErrors.PollNotFound);

        var questionIsExists = await _context.Questions.AnyAsync(x => x.Content == request.Content && x.PollId == pollId, cancellationToken: cancellationToken);

        if (questionIsExists)
            return Result.Failure<QuestionResponse>(QuestionErrors.DuplicatedQuestionContent);

        var question = request.Adapt<Question>();
        question.PollId = pollId;

        //request.Answers.ForEach(answer => question.Answers.Add(new Answer { Content = answer }));

        await _context.Questions.AddAsync(question, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        //await _outputCacheStore.EvictByTagAsync("availableQuestions", cancellationToken);
        //_memoryCache.Remove(key: $"{_cachePrefix}-{pollId}");
        //await _cacheService.RemoveAsync($"{_cachePrefix}-{pollId}", cancellationToken);
        await _hybridCache.RemoveAsync($"{_cachePrefix}-{pollId}", cancellationToken);

        return Result.Success(question.Adapt<QuestionResponse>());
    }

    public async Task<Result> UpdateAsync(int pollId, int id, QuestionRequest request, CancellationToken cancellationToken = default)
    {
        var questionIsExists = await _context.Questions
            .AnyAsync(x => x.PollId == pollId
                && x.Id != id
                && x.Content == request.Content,
                cancellationToken
            );

        if (questionIsExists)
            return Result.Failure(QuestionErrors.DuplicatedQuestionContent);

        var question = await _context.Questions
            .Include(x => x.Answers)
            .SingleOrDefaultAsync(x => x.PollId == pollId && x.Id == id, cancellationToken);

        if (question is null)
            return Result.Failure(QuestionErrors.QuestionNotFound);

        question.Content = request.Content;

        //current answers
        var currentAnswers = question.Answers.Select(x => x.Content).ToList();

        //add new answer
        var newAnswers = request.Answers.Except(currentAnswers).ToList();

        newAnswers.ForEach(answer =>
        {
            question.Answers.Add(new Answer { Content = answer });
        });

        question.Answers.ToList().ForEach(answer =>
        {
            answer.IsActive = request.Answers.Contains(answer.Content);
        });

        await _context.SaveChangesAsync(cancellationToken);
        //await _outputCacheStore.EvictByTagAsync("availableQuestions", cancellationToken);
        //_memoryCache.Remove(key: $"{_cachePrefix}-{pollId}");
        //await _cacheService.RemoveAsync($"{_cachePrefix}-{pollId}", cancellationToken);
        await _hybridCache.RemoveAsync($"{_cachePrefix}-{pollId}", cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ToggleStatusAsync(int pollId, int id, CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions.SingleOrDefaultAsync(x => x.PollId == pollId && x.Id == id, cancellationToken);

        if (question is null)
            return Result.Failure(QuestionErrors.QuestionNotFound);

        question.IsActive = !question.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
        //await _outputCacheStore.EvictByTagAsync("availableQuestions", cancellationToken);
        //_memoryCache.Remove(key: $"{_cachePrefix}-{pollId}");
        //await _cacheService.RemoveAsync($"{_cachePrefix}-{pollId}", cancellationToken);
        await _hybridCache.RemoveAsync($"{_cachePrefix}-{pollId}", cancellationToken);

        return Result.Success();
    }
}