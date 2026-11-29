using Majstorio.Model.Requests.TradespersonProfile;
using Majstorio.Services.Constants;
using Majstorio.WebAPI.Services;
using Majstorio.WebAPI.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Majstorio.WebAPI.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class TradespersonProfilesController : ControllerBase
{
    private readonly ITradespersonProfileService _profileService;
    private readonly ResultToStatusCodeMapper _resultMapper;

    public TradespersonProfilesController(ITradespersonProfileService profileService, ResultToStatusCodeMapper resultMapper)
    {
        _profileService = profileService;
        _resultMapper = resultMapper;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] TradespersonProfileSearchRequest search)
        => _resultMapper.Map(await _profileService.GetProfilesAsync(User.ToCurrentUser(), search));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => _resultMapper.Map(await _profileService.GetProfileByIdAsync(User.ToCurrentUser(), id));

    [Authorize(Roles = RoleNames.Customer)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TradespersonProfileCreateRequest request)
        => _resultMapper.Map(await _profileService.CreateProfileAsync(User.ToCurrentUser(), request));

    [Authorize(Roles = RoleNames.Administrator)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TradespersonProfileUpdateRequest request)
    {
        request.Id = id;
        return _resultMapper.Map(await _profileService.UpdateProfileAsync(request));
    }

    // Approving the profile is what gives its user the Tradesperson role.
    [Authorize(Roles = RoleNames.Administrator)]
    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve(int id)
        => _resultMapper.Map(await _profileService.ApproveProfileAsync(User.ToCurrentUser(), id));

    [Authorize(Roles = RoleNames.Administrator)]
    [HttpPut("{id:int}/active")]
    public async Task<IActionResult> SetActive(int id, [FromBody] TradespersonProfileActiveRequest request)
    {
        request.Id = id;
        return _resultMapper.Map(await _profileService.SetProfileActiveAsync(request));
    }
}
