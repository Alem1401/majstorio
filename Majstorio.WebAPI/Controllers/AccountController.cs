using Majstorio.Model.Requests.User;
using Majstorio.WebAPI.Services;
using Majstorio.WebAPI.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Majstorio.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class AccountController : ControllerBase
{
    private const string PhotoRoute = "Account/photos/";

    private readonly IUserService _userService;
    private readonly ProfileImageStore _imageStore;
    private readonly ResultToStatusCodeMapper _resultMapper;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IUserService userService, ProfileImageStore imageStore, ResultToStatusCodeMapper resultMapper,
        ILogger<AccountController> logger)
    {
        _userService = userService;
        _imageStore = imageStore;
        _resultMapper = resultMapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
        => _resultMapper.Map(await _userService.GetUserByIdAsync(User.ToCurrentUser().Id));

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] MyProfileUpdateRequest request)
        => _resultMapper.Map(await _userService.UpdateMyProfileAsync(User.ToCurrentUser().Id, request));

    [HttpPost("photo")]
    [RequestSizeLimit(ProfileImageStore.MaxBytes * 3)]
    [RequestFormLimits(MultipartBodyLengthLimit = ProfileImageStore.MaxBytes * 3)]
    public async Task<IActionResult> UploadPhoto(IFormFile? file)
    {
        if (file == null)
            return BadRequest(new { message = "Choose a photo to upload." });

        await using var content = file.OpenReadStream();
        var (fileName, error) = await _imageStore.SaveAsync(content, file.Length);
        if (fileName == null)
            return BadRequest(new { message = error });

        var result = await _userService.SetProfileImageAsync(User.ToCurrentUser().Id, PhotoRoute + fileName);
        if (!result.IsSuccess)
        {
            DeleteQuietly(fileName);
            return _resultMapper.Map(result);
        }

        DeleteQuietly(StoredFileName(result.Value));
        return Ok();
    }

    [HttpDelete("photo")]
    public async Task<IActionResult> DeletePhoto()
    {
        var result = await _userService.SetProfileImageAsync(User.ToCurrentUser().Id, null);
        if (!result.IsSuccess)
            return _resultMapper.Map(result);

        DeleteQuietly(StoredFileName(result.Value));
        return Ok();
    }

    [HttpGet("photos/{fileName}")]
    public IActionResult GetPhoto(string fileName)
    {
        var file = _imageStore.Find(fileName);
        return file == null ? NotFound() : PhysicalFile(file.Value.Path, file.Value.ContentType);
    }

    private void DeleteQuietly(string? fileName)
    {
        try
        {
            _imageStore.Delete(fileName);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning(exception, "The old profile photo {FileName} could not be deleted.", fileName);
        }
    }

    private static string? StoredFileName(string? profileImageUrl)
        => profileImageUrl != null && profileImageUrl.StartsWith(PhotoRoute, StringComparison.Ordinal)
            ? profileImageUrl[PhotoRoute.Length..]
            : null;
}
