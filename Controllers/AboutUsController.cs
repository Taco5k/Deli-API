using Deli.Services;
using Microsoft.AspNetCore.Mvc;
using Deli.DATA.DTOs;
using Deli.Entities;
using Deli.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace Deli.Controllers
{
    [ServiceFilter(typeof(AuthorizeActionFilter))]
    public class AboutUsController : BaseController
    {
        private readonly IAboutUsServices _aboutUsServices;

        public AboutUsController(IAboutUsServices aboutUsServices)
        {
            _aboutUsServices = aboutUsServices;
        }
        [AllowAnonymous]
        [HttpGet("GetDeliDifference")]
        public async Task<ActionResult<DeliDifferenceDto>> GetDeliDifference() => Ok(await _aboutUsServices.GetDeliDifference(Language));
        [Authorize]
        [HttpPut("UpdateDeliDifference")]
        public async Task<ActionResult> UpdateDeliDifference(DeliDifferenceUpdate deliDifferenceUpdate) => Ok(await _aboutUsServices.Update(deliDifferenceUpdate,Language));
        [AllowAnonymous]
        [HttpGet("GetOurMission")]
        public async Task<ActionResult<OurMissionDto>> GetOurMission() => Ok(await _aboutUsServices.GetOurMission(Language));
        [Authorize]
        [HttpPut("UpdateOurMission")]
        public async Task<ActionResult> UpdateOurMission( OurMissionUpdate ourMissionUpdate) => Ok(await _aboutUsServices.Update(ourMissionUpdate,Language));
        [AllowAnonymous]
        [HttpGet("GetMileStone")]
        public async Task<ActionResult<MileStone>> GetMileStone(Guid id) => Ok(await _aboutUsServices.GetById(id,Language));
        [Authorize]
        [HttpPost("CreateMileStone")]
        public async Task<ActionResult<MileStone>> CreateMileStone(MileStoneForm milestoneForm) => Ok(await _aboutUsServices.Create(milestoneForm,Language));
        [AllowAnonymous]
        [HttpGet("GetAllMileStones")]
        public async Task<ActionResult<List<MileStoneDto>>> GetAllMileStones([FromQuery] MileStoneFilter filter) => Ok(await _aboutUsServices.GetAll(filter,Language),filter.PageNumber,filter.PageSize);
        [Authorize]
        [HttpPut("UpdateMileStone/{id}")]
        public async Task<ActionResult<MileStone>> UpdateMileStone(Guid id, MileStoneUpdate milestoneUpdate) => Ok(await _aboutUsServices.Update(id, milestoneUpdate,Language));
        [Authorize]
        [HttpDelete("DeleteMileStone/{id}")]
        public async Task<ActionResult<MileStone>> DeleteMileStone(Guid id) => Ok(await _aboutUsServices.Delete(id,Language));
        [AllowAnonymous]
        [HttpGet("GetQualityTools")]
        public async Task<ActionResult<QualityToolsDto>> GetQualityTools() => Ok(await _aboutUsServices.GetQualityTools(Language));
        [Authorize]
        [HttpPut("UpdateQualityTools")]
        public async Task<ActionResult> UpdateQualityTools( QualityToolsUpdate qualityToolsUpdate) => Ok(await _aboutUsServices.Update( qualityToolsUpdate,Language));
    }
}