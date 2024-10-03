using Deli.DATA.DTOs;
using Deli.Helpers;
using Deli.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Deli.Controllers;
[ServiceFilter(typeof(AuthorizeActionFilter))]
public class ExcelController : BaseController
{
    private readonly IExcelServices _excelServices;

    public ExcelController(IExcelServices excelServices)
    {
        _excelServices = excelServices;
    }
    //[HttpPost]
 //   public async Task<ActionResult> ImportItemsFromExcel(string filePath, string language, Guid id)
  //  {
  //      var result = await _excelServices.ImportItemsFromExcel(filePath, language, id);
 //       return Ok(result);
  //  }
    [Authorize]
    [HttpGet]
    public async Task<ActionResult> ExportItemsToExcel([FromQuery] List<string> Fields,[FromQuery] ItemFilter filter)
    {
       
        return Ok( await _excelServices.ExportItemsToExcel(Id, Fields, filter));
    }
    //[Authorize]
    [HttpGet("FieldsNames")]
    public async Task<ActionResult> GetFieldsNames()
    {
        return Ok(await _excelServices.GetFieldsNames());
    }
}