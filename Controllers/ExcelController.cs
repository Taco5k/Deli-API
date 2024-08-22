using Deli.Services;
using Microsoft.AspNetCore.Mvc;

namespace Deli.Controllers;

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
    [HttpGet]
    public async Task<ActionResult> ExportItemsToExcel()
    {
        await _excelServices.ExportItemsToExcel(Id);
        return Ok();
    }
}