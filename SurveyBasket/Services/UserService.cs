using SurveyBasket.Contracts.Users;

namespace SurveyBasket.Services;

public class UserService(UserManager<ApplicationUser> userManager,
    IRoleService roleService,
    ApplicationDbContext context) : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IRoleService _roleService = roleService;
    private readonly ApplicationDbContext _context = context;
    public async Task<IEnumerable<UserResponse>> GetAllAsync(CancellationToken cancellationToken = default) =>
    await (from u in _context.Users
           join ur in _context.UserRoles
           on u.Id equals ur.UserId
           join r in _context.Roles
           on ur.RoleId equals r.Id into roles
           where !roles.Any(x => x.Name == DefaultRoles.Member.Name)
           select new
           {
               u.Id,
               u.FirstName,
               u.LastName,
               u.Email,
               u.IsDisabled,
               Roles = roles.Select(x => x.Name!).ToList()
           }
            )
            .GroupBy(u => new { u.Id, u.FirstName, u.LastName, u.Email, u.IsDisabled })
            .Select(u => new UserResponse
            (
                u.Key.Id,
                u.Key.FirstName,
                u.Key.LastName,
                u.Key.Email,
                u.Key.IsDisabled,
                u.SelectMany(x => x.Roles)
            ))
           .ToListAsync(cancellationToken);

    public async Task<Result<UserResponse>> GetAsync(string id)
    {
        if (await _userManager.FindByIdAsync(id) is not { } user)
            return Result.Failure<UserResponse>(UserErrors.UserNotFound);

        var userRoles = await _userManager.GetRolesAsync(user);

        var response = (user, userRoles).Adapt<UserResponse>();

        return Result.Success(response);
        //////////// Another way without using Mapster 
        //var response = new UserResponse(
        //    user.Id,
        //    user.FirstName,
        //    user.LastName,
        //    user.Email!,
        //    user.IsDisabled,
        //    userRoles
        //);
        //return Result.Success(response);
        /*Another way wirh query syntax and without using Mapster And you can use mapster as well if you want
public async Task<Result<UserResponse>> GetAsync(string id, CancellationToken cancellationToken = default)
{
    var result = await (from u in _context.Users
                        where u.Id == id
                        join ur in _context.UserRoles on u.Id equals ur.UserId
                        join r in _context.Roles on ur.RoleId equals r.Id into roles
                        select new
                        {
                            u.Id,
                            u.FirstName,
                            u.LastName,
                            u.Email,
                            u.IsDisabled,
                            Roles = roles.Select(x => x.Name!).ToList()
                        })
                .GroupBy(u => new { u.Id, u.FirstName, u.LastName, u.Email, u.IsDisabled })
                .Select(g => new UserResponse
                (
                    g.Key.Id,
                    g.Key.FirstName,
                    g.Key.LastName,
                    g.Key.Email,
                    g.Key.IsDisabled,
                    g.SelectMany(x => x.Roles)
                ))
                .FirstOrDefaultAsync(cancellationToken);

    if (result is null)
        return Result.Failure<UserResponse>(UserErrors.UserNotFound);

    return Result.Success(result);
}
        //==========================================

        public async Task<Result<UserResponse>> GetAsync(string id, CancellationToken cancellationToken = default)
{
    var user = await _context.Users
        .Where(u => u.Id == id)
        .Select(u => new
        {
            u.Id,
            u.FirstName,
            u.LastName,
            u.Email,
            u.IsDisabled,
            Roles = (from ur in _context.UserRoles
                     join r in _context.Roles on ur.RoleId equals r.Id
                     where ur.UserId == u.Id
                     select r.Name)
                    .ToList()
        })
        .FirstOrDefaultAsync(cancellationToken);

    if (user is null)
        return Result.Failure<UserResponse>(UserErrors.UserNotFound);

    var response = new UserResponse(
        user.Id,
        user.FirstName,
        user.LastName,
        user.Email,
        user.IsDisabled,
        user.Roles
    );

    return Result.Success(response);
}
     //   ===============
        var result = await _context.Users
    .Where(u => u.Id == id)
    .Select(u => new UserResponse(
        u.Id,
        u.FirstName,
        u.LastName,
        u.Email,
        u.IsDisabled,
        _context.UserRoles
            .Where(ur => ur.UserId == u.Id)
            .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
            .ToList()   // ← هنا القائمة جاهزة: ["Admin", "Editor"]
    ))
    .FirstOrDefaultAsync();
         */

    }

    public async Task<Result<UserResponse>> AddAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        /*
         there is another scenario you can do 
         don't set password when create user send email link 
         when open it show him screen to set password and
         send to me code,password and emai
         after set  do 2 things  
         1.set password of user   , 2.confirm email with code
         then let user sign in🎯

         note / use this overload in register await _userManager.CreateAsync(user)
         */
        var emailIsExists = await _userManager.Users.AnyAsync(x => x.Email == request.Email, cancellationToken);

        if (emailIsExists)
            return Result.Failure<UserResponse>(UserErrors.DuplicatedEmail);

        var allowedRoles = await _roleService.GetAllAsync(cancellationToken: cancellationToken);

        if (request.Roles.Except(allowedRoles.Select(x => x.Name)).Any())
            return Result.Failure<UserResponse>(UserErrors.InvalidRoles);

        var user = request.Adapt<ApplicationUser>();

        var result = await _userManager.CreateAsync(user, request.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRolesAsync(user, request.Roles);

            var response = (user, request.Roles).Adapt<UserResponse>();

            return Result.Success(response);
        }

        var error = result.Errors.First();

        return Result.Failure<UserResponse>(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<Result> UpdateAsync(string id, UpdateUserRequest request, CancellationToken cancellationToken = default)
    {
        var emailIsExists = await _userManager.Users.AnyAsync(x => x.Email == request.Email && x.Id != id, cancellationToken);

        if (emailIsExists)
            return Result.Failure(UserErrors.DuplicatedEmail);

        var allowedRoles = await _roleService.GetAllAsync(cancellationToken: cancellationToken);

        if (request.Roles.Except(allowedRoles.Select(x => x.Name)).Any())
            return Result.Failure(UserErrors.InvalidRoles);

        if (await _userManager.FindByIdAsync(id) is not { } user)
            return Result.Failure(UserErrors.UserNotFound);

        user = request.Adapt(user);

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
        {
            /*
             // 1. جلب الأدوار الحالية
             var currentRoles = await _userManager.GetRolesAsync(user);
             // 2. حذف الأدوار القديمة
             if (currentRoles.Any())
              {
                  var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                  if (!removeResult.Succeeded)
                   {
                        return Result.Failure(removeResult.Errors);
                    }
               }
             */
            await _context.UserRoles
                .Where(x => x.UserId == id)
                .ExecuteDeleteAsync(cancellationToken);

            await _userManager.AddToRolesAsync(user, request.Roles);

            return Result.Success();
        }

        var error = result.Errors.First();

        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<Result> ToggleStatus(string id)
    {
        if (await _userManager.FindByIdAsync(id) is not { } user)
            return Result.Failure(UserErrors.UserNotFound);

        user.IsDisabled = !user.IsDisabled;

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
            return Result.Success();

        var error = result.Errors.First();

        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<Result> Unlock(string id)
    {
        if (await _userManager.FindByIdAsync(id) is not { } user)
            return Result.Failure(UserErrors.UserNotFound);

        var result = await _userManager.SetLockoutEndDateAsync(user, null);

        if (result.Succeeded)
            return Result.Success();

        var error = result.Errors.First();

        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<Result<UserProfileResponse>> GetProfileAsync(string userId)
    {
        //var user = await _userManager.FindByIdAsync(userId);

        var user = await _userManager.Users
            .Where(x => x.Id == userId)
            .ProjectToType<UserProfileResponse>()
            .SingleAsync();

        //return Result.Success(user.Adapt<UserProfileResponse>());
        return Result.Success(user);
    }
    public async Task<Result> UpdateProfileAsync(string userId, UpdateProfileRequest request)
    {
        //var user = await _userManager.FindByIdAsync(userId);

        //user = request.Adapt(user);

        //await _userManager.UpdateAsync(user!);

        await _userManager.Users//Or context.Users
            .Where(x => x.Id == userId)
            .ExecuteUpdateAsync(setters => //2 extensions: ExecuteUpdateAsync and ExecuteDeleteAsync => to send update/delete command directly to the database without loading entities into memory
                setters
                    .SetProperty(x => x.FirstName, request.FirstName)
                    .SetProperty(x => x.LastName, request.LastName)
            );

        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId);

        var result = await _userManager.ChangePasswordAsync(user!, request.CurrentPassword, request.NewPassword);

        if (result.Succeeded)
            return Result.Success();

        var error = result.Errors.First();

        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

}