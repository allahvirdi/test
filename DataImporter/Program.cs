using DataImporter.Data;
using DigitalArchive.Core.Entities;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

public class Program
{
    public static async Task Main(string[] args)
    {
        ExcelPackage.License.SetNonCommercialOrganization("DigitalArchive Project");

        var documentTypes = ReadDocumentTypesFromExcel("DocumentTypes.xlsx");

        using (var context = new DigitalArchiveDbContext())
        {
            // Ensure the database is created
            await context.Database.EnsureCreatedAsync();

            var organizations = context.Organizations.ToList();

            if (!organizations.Any())
            {
                Console.WriteLine("No organizations found in the database. Please add some organizations first.");
                // Adding a sample organization for demonstration purposes
                var ministry = new Organization { Name = "وزارت آموزش و پرورش", Type = OrganizationType.Ministry };
                context.Organizations.Add(ministry);
                await context.SaveChangesAsync();
                organizations = context.Organizations.ToList();
                Console.WriteLine("Added a sample organization: 'وزارت آموزش و پرورش'");
            }

            foreach (var org in organizations)
            {
                foreach (var docType in documentTypes)
                {
                    var newDocType = new DocumentType
                    {
                        Name = docType.Name,
                        Code = docType.Code,
                        Description = docType.Description,
                        OrganizationId = org.Id,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };
                    context.DocumentTypes.Add(newDocType);
                }
            }

            await context.SaveChangesAsync();
        }

        Console.WriteLine("Successfully imported document types for all organizations.");
    }

    private static List<DocumentType> ReadDocumentTypesFromExcel(string filePath)
    {
        var documentTypes = new List<DocumentType>();
        var fileInfo = new FileInfo(filePath);

        if (!fileInfo.Exists)
        {
            throw new FileNotFoundException("The specified excel file was not found.", filePath);
        }

        using (var package = new ExcelPackage(fileInfo))
        {
            var worksheet = package.Workbook.Worksheets.FirstOrDefault();
            if (worksheet == null)
            {
                throw new Exception("No worksheet found in the excel file.");
            }

            var rowCount = worksheet.Dimension.Rows;

            for (int row = 2; row <= rowCount; row++)
            {
                documentTypes.Add(new DocumentType
                {
                    Name = worksheet.Cells[row, 1].Value?.ToString()?.Trim() ?? string.Empty,
                    Code = worksheet.Cells[row, 2].Value?.ToString()?.Trim(),
                    Description = worksheet.Cells[row, 3].Value?.ToString()?.Trim()
                });
            }
        }

        return documentTypes;
    }
}