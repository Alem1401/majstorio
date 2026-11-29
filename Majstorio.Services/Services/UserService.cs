using Majstorio.Model.Requests.User;
using Majstorio.Model.Responses;
using Majstorio.Model.Responses.User;
using Majstorio.Model.Results;
using Majstorio.Services.Database;
using Majstorio.Services.Enums;
using Majstorio.Services.Extensions;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Majstorio.Services.Services;

public class UserService : IUserService
{
    private const string NotFoundMessage = "User not found.";
    private const string EmailTakenMessage = "A user with this email already exists.";
    private const string UserNameTakenMessage = "A user with this user name already exists.";

    private readonly MajstorioDbContext _ctx;
    private readonly IMapper _mapper;
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(MajstorioDbContext ctx, IMapper mapper, UserManager<ApplicationUser> userManager)
    {
        _ctx = ctx;
        _mapper = mapper;
        _userManager = userManager;
    }

    public async Task<Result<PagedResponse<UserResponse>>> GetUsersAsync(UserSearchRequest search)
    {
        var query = _ctx.ApplicationUsers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            var name = search.Name.Trim();
            query = query.Where(user => (user.UserName ?? string.Empty).Contains(name)
                || user.FirstName.Contains(name) || user.LastName.Contains(name));
        }

        if (search.IsActive.HasValue)
            query = query.Where(user => user.IsActive == search.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(search.Role))
        {
            var role = Enum.Parse<UserRole>(search.Role, ignoreCase: true);
            query = query.Where(user => user.Role == role);
        }

        var page = await query
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .ThenBy(user => user.Id)
            .ToPagedAsync(search, users => _mapper.Map<List<UserResponse>>(users));

        return Result<PagedResponse<UserResponse>>.Success(page);
    }

    public async Task<Result<UserResponse>> GetUserByIdAsync(int id)
    {
        var user = await _ctx.ApplicationUsers.AsNoTracking().FirstOrDefaultAsync(user => user.Id == id);
        if (user == null)
            return Result<UserResponse>.Failure(ErrorType.NotFound, NotFoundMessage);

        return Result<UserResponse>.Success(_mapper.Map<UserResponse>(user));
    }

    public async Task<Result> CreateUserAsync(UserCreateRequest request)
    {
        if (await _ctx.ApplicationUsers.AnyAsync(user => user.Email == request.Email))
            return Result.Failure(ErrorType.Conflict, EmailTakenMessage);

        if (await _ctx.ApplicationUsers.AnyAsync(user => user.UserName == request.UserName))
            return Result.Failure(ErrorType.Conflict, UserNameTakenMessage);

        var user = _mapper.Map<ApplicationUser>(request);
        // Identity hashes the password and saves the account.
        return ToResult(await _userManager.CreateAsync(user, request.Password));
    }

    public async Task<Result> UpdateUserAsync(UserUpdateRequest request)
    {
        var user = await _ctx.ApplicationUsers.FirstOrDefaultAsync(user => user.Id == request.Id);
        if (user == null)
            return Result.Failure(ErrorType.NotFound, NotFoundMessage);

        if (await _ctx.ApplicationUsers.AnyAsync(other => other.Email == request.Email && other.Id != request.Id))
            return Result.Failure(ErrorType.Conflict, EmailTakenMessage);

        if (await _ctx.ApplicationUsers.AnyAsync(other => other.UserName == request.UserName && other.Id != request.Id))
            return Result.Failure(ErrorType.Conflict, UserNameTakenMessage);

        if (request.Role != null)
        {
            var role = Enum.Parse<UserRole>(request.Role, ignoreCase: true);
            // A tradesperson needs a profile with a city and services, so that role is never set from this form.
            if (role != user.Role && (role == UserRole.Tradesperson || user.Role == UserRole.Tradesperson))
                return Result.Failure(ErrorType.Conflict,
                    "The tradesperson role is granted or removed through the tradesperson profile, not by editing the user.");

            // Tokens issued so far still carry the old role, so they stop working and the user signs in again.
            if (role != user.Role)
                user.TokenVersion++;

            user.Role = role;
        }

        _mapper.Map(request, user);
        // Saves the changes and keeps Identity's normalized user name and e-mail up to date.
        return ToResult(await _userManager.UpdateAsync(user));
    }

    public async Task<Result> UpdateMyProfileAsync(int userId, MyProfileUpdateRequest request)
    {
        var user = await _ctx.ApplicationUsers.FirstOrDefaultAsync(user => user.Id == userId);
        if (user == null)
            return Result.Failure(ErrorType.NotFound, NotFoundMessage);

        var email = request.Email.Trim();
        // E-mail addresses are compared without regard to letter case, the same way SQL Server compares them.
        var lowerEmail = email.ToLower();
        if (await _ctx.ApplicationUsers.AnyAsync(other => (other.Email ?? string.Empty).ToLower() == lowerEmail && other.Id != userId))
            return Result.Failure(ErrorType.Conflict, EmailTakenMessage);

        user.Email = email;
        user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        try
        {
            return ToResult(await _userManager.UpdateAsync(user));
        }
        catch (DbUpdateException exception) when (exception.IsUniqueViolation())
        {
            // Another account took the same e-mail between the check above and this save.
            return Result.Failure(ErrorType.Conflict, EmailTakenMessage);
        }
    }

    public async Task<Result<string?>> SetProfileImageAsync(int userId, string? profileImageUrl)
    {
        var user = await _ctx.ApplicationUsers.FirstOrDefaultAsync(user => user.Id == userId);
        if (user == null)
            return Result<string?>.Failure(ErrorType.NotFound, NotFoundMessage);

        var previous = user.ProfileImageUrl;
        user.ProfileImageUrl = profileImageUrl;
        await _ctx.SaveChangesAsync();
        return Result<string?>.Success(previous);
    }

    public async Task<Result> DeleteUserAsync(UserDeleteRequest request)
    {
        var user = await _ctx.ApplicationUsers.FirstOrDefaultAsync(user => user.Id == request.Id);
        if (user == null)
            return Result.Failure(ErrorType.NotFound, NotFoundMessage);

        // Users that other records still point to are deactivated instead, so the history stays intact.
        var isUsed = await _ctx.TradespersonProfiles.AnyAsync(profile => profile.UserId == user.Id || profile.ApprovedByUserId == user.Id)
            || await _ctx.ServiceRequests.AnyAsync(serviceRequest => serviceRequest.CustomerId == user.Id)
            || await _ctx.Offers.AnyAsync(offer => offer.DecidedByUserId == user.Id)
            || await _ctx.Reviews.AnyAsync(review => review.CustomerId == user.Id)
            || await _ctx.NewsPosts.AnyAsync(post => post.AuthorId == user.Id)
            || await _ctx.Notifications.AnyAsync(notification => notification.UserId == user.Id)
            || await _ctx.SearchLogs.AnyAsync(log => log.UserId == user.Id)
            || await _ctx.StatusHistories.AnyAsync(history => history.ChangedByUserId == user.Id)
            || await _ctx.Refunds.AnyAsync(refund => refund.RequestedByUserId == user.Id);
        if (isUsed)
            return Result.Failure(ErrorType.Conflict,
                "This user has requests, offers, reviews or other records, so the account cannot be deleted. Deactivate it instead.");

        _ctx.ApplicationUsers.Remove(user);
        await _ctx.SaveChangesAsync();
        return Result.Success();
    }

    private static Result ToResult(IdentityResult result) => result.Succeeded
        ? Result.Success()
        : Result.Failure(ErrorType.Validation, result.Errors.First().Description);
}
