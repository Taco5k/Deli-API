using System.Data;
using System.Reflection;
using AutoMapper;
using Deli.DATA.DTOs;
using Deli.DATA.DTOs.Item;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace Deli.Services;

public interface IExcelServices
{
    Task<object> ImportItemsFromExcel(string filePath, string language, Guid id);
    Task<(string file, string? error)> ExportItemsToExcel(Guid userId);
    Task<(List<string> Fields,string? error)> GetFieldsNames();
}


public class ExcelServices : IExcelServices
{
    private readonly IMapper _mapper;
    private readonly IItemServices _itemServices;
    private readonly IWebHostEnvironment _env;

    public ExcelServices(IMapper mapper, IItemServices itemServices, IWebHostEnvironment env)
    {
        _mapper = mapper;
        _itemServices = itemServices;
        _env = env;
    }
   

        public async Task<object> ImportItemsFromExcel(string filePath, string language, Guid id)
        {
            int ItemCount = 0;
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0]; // assuming you want the first worksheet

                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++)
                {
                    var itemForm = new ItemForm
                    {
                        Name = worksheet.Cells[row, 1].Value.ToString(),
                        ArName = worksheet.Cells[row, 2].Value.ToString(),
                        MainDetails = worksheet.Cells[row, 3].Value.ToString(),
                        ArMainDetails = worksheet.Cells[row, 4].Value.ToString(),
                        Description = worksheet.Cells[row, 5].Value.ToString(),
                        ArDescription = worksheet.Cells[row, 6].Value.ToString(),
                        // Assuming AdditionalInfo is a string representation of a Dictionary
                        AdditionalInfo = JsonConvert.DeserializeObject<Dictionary<string, string>>(worksheet.Cells[row, 7].Value.ToString()),
                        MainImage = worksheet.Cells[row, 8].Value.ToString(),
                        RefNumber = worksheet.Cells[row, 9].Value.ToString(),
                        Price = double.Parse(worksheet.Cells[row, 10].Value.ToString()),
                        Quantity = int.Parse(worksheet.Cells[row, 11].Value.ToString())
                    };

                    var (item, error) = await _itemServices.Create(itemForm, language, id);
                    if (error != null)
                    {
                       continue;
                    }
                    ItemCount++;
                }
                return new { Message= $"{ ItemCount }Items imported successfully"};
                
            }
        }
       public async Task<(string file, string? error)> ExportItemsToExcel(Guid userId)
{
    var (itemsDto, totalCount, error) = await _itemServices.GetAll(userId, new ItemFilter{PageSize = 0}, "en");
    var items = _mapper.Map<List<ExcelItemDto>>(itemsDto);
    string fileName = $"Items_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
    string attachmentsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Attachments");

    if (!Directory.Exists(attachmentsDir))
    {
        Directory.CreateDirectory(attachmentsDir);
    }

    string filePath = Path.Combine(attachmentsDir, fileName);
    using (var package = new ExcelPackage())
    {
        var worksheet = package.Workbook.Worksheets.Add("Items");

        // Set column widths
        worksheet.Column(1).Width = 35; // EnName
        worksheet.Column(2).Width = 35; // ArName
        worksheet.Column(3).Width = 20; // RefNumber
        worksheet.Column(4).Width = 10; // TimesSold
        worksheet.Column(5).Width = 10; // Price
        worksheet.Column(6).Width = 10; // Quantity

        // Write headers
        worksheet.Cells[1, 1].Value = "EnName";
        worksheet.Cells[1, 2].Value = "ArName";
        worksheet.Cells[1, 3].Value = "RefNumber";
        worksheet.Cells[1, 4].Value = "TimesSold";
        worksheet.Cells[1, 5].Value = "Price";
        worksheet.Cells[1, 6].Value = "Quantity";

        // Write data
        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];

            worksheet.Cells[i + 2, 1].Value = item.EnName;
            worksheet.Cells[i + 2, 2].Value = item.ArName;
            worksheet.Cells[i + 2, 3].Value = item.RefNumber;
            worksheet.Cells[i + 2, 4].Value = item.TimesSold;
            worksheet.Cells[i + 2, 5].Value = item.Price;
            worksheet.Cells[i + 2, 6].Value = item.Quantity;
        }

        // Save to file
        using (var stream = File.Create(filePath))
        {
            await package.SaveAsAsync(stream);
        }
    }

    string relativeFilePath = Path.Combine("Attachments", fileName);
    return (relativeFilePath, null);
}

public async Task<(List<string> Fields, string? error)> GetFieldsNames()
{
    var type = typeof(ExcelFields);
    var properties = type.GetProperties();
    var fields = properties.Select(p => p.Name).ToList();
    return (fields, null);
}
       
        
        
    
    
   
}