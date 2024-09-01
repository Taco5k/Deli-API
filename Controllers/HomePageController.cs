using Deli.DATA.DTOs;
using Deli.Helpers;
using Deli.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Deli.Controllers;

[ServiceFilter(typeof(AuthorizeActionFilter))]
public class HomePageController : BaseController
{
    private readonly IHomepageServices _homepageServices;

    public HomePageController(IHomepageServices homepageServices)
    {
        _homepageServices = homepageServices;
    }
    [AllowAnonymous]
    [HttpGet("DiscoverDeli")]
    public async Task<ActionResult<DiscoverDeliDto>> GetDiscoverDeli() =>
        Ok(await _homepageServices.GetDiscoverDeli(Language));
    [Authorize]
    [HttpPut("DiscoverDeli")]
    public async Task<ActionResult> Update(DiscoverDeliUpdate discoverDeliUpdate) =>
        Ok(await _homepageServices.Update( discoverDeliUpdate, Language));

    [AllowAnonymous]
    [HttpGet("WhoAreWe")]
    public async Task<ActionResult<WhoAreWeDto>> GetMyWhoAreWe() => Ok(await _homepageServices.GetMyWhoAreWe(Language));
    [Authorize]
    [HttpPut("WhoAreWe")]
    public async Task<ActionResult> Update( WhoAreWeUpdate whoAreWeUpdate) =>
        Ok(await _homepageServices.Update( whoAreWeUpdate, Language));
    [AllowAnonymous]
    [HttpGet("Statistics")]
    public async Task<ActionResult<List<StatisticssDto>>> Get() => Ok(await _homepageServices.GetStats(Language));

    [Authorize]
    [HttpPut("Statistics")]
    public async Task<ActionResult> Update([FromBody] StatisticsUpdate statisticsUpdate)
    {
        return Ok(await _homepageServices.Update(statisticsUpdate));
    }
}

