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
    Task<(string file, string? error)> ExportItemsToExcel(Guid userId, List<string> Fields, ItemFilter filter);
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
       public async Task<(string file, string? error)> ExportItemsToExcel(Guid userId, List<string> Fields, ItemFilter filter)
{
    if(Fields.Count == 0)
    {
        Fields = new List<string> {"EnName", "ArName", "RefNumber", "TimesSold", "Price", "AvailableQuantity","ReservedQuantity","TotalQuantity", "CategoryName"};
    }
    filter.PageSize = 0;
    var (itemsDto, totalCount, error) = await _itemServices.GetAll(userId, filter, "en");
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

        foreach (var field in Fields)
        {
            worksheet.Column(Fields.IndexOf(field) + 1).Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            worksheet.Cells[1, Fields.IndexOf(field) + 1].Value = field;
        }
        
        // Write data
        for (int i = 0; i < itemsDto.Count; i++)
        {
            var item = itemsDto[i];
            foreach (var field in Fields)
            {
                PropertyInfo property = item.GetType().GetProperty(field);
                if (property != null)
                {
                    worksheet.Cells[i + 2, Fields.IndexOf(field) + 1].Value = property.GetValue(item);
                }
            }
        }
        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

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