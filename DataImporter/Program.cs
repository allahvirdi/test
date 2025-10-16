using DataImporter.Data;
using DigitalArchive.Core.Entities;
using Microsoft.EntityFrameworkCore;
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

        using (var context = new DigitalArchiveDbContext())
        {
            // Ensure the database is created
            await context.Database.EnsureCreatedAsync();

            // Use a transaction to manage IDENTITY_INSERT
            using (var transaction = await context.Database.BeginTransactionAsync())
            {
                // Import Organizations
                var organizations = ReadOrganizationsFromExcel("Organizations.xlsx");
                if (organizations.Any())
                {
                    // Clear existing data
                    context.DocumentTypes.RemoveRange(context.DocumentTypes);
                    context.Organizations.RemoveRange(context.Organizations);
                    await context.SaveChangesAsync();

                    // Enable IDENTITY_INSERT for Organizations table
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Organizations ON");

                    context.Organizations.AddRange(organizations);
                    await context.SaveChangesAsync();

                    // Disable IDENTITY_INSERT
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT dbo.Organizations OFF");

                    Console.WriteLine($"{organizations.Count} organizations imported successfully.");
                }
                else
                {
                    Console.WriteLine("No organizations found in Organizations.xlsx.");
                    await transaction.RollbackAsync();
                    return;
                }

                // Commit the transaction for organizations
                await transaction.CommitAsync();
            }


            // Import Document Types for each organization
            var documentTypes = ReadDocumentTypesFromExcel("DocumentTypes.xlsx");
            if (documentTypes.Any())
            {
                var allOrgs = context.Organizations.ToList();
                foreach (var org in allOrgs)
                {
                    foreach (var docTypeTemplate in documentTypes)
                    {
                        var newDocType = new DocumentType
                        {
                            Name = docTypeTemplate.Name,
                            Code = docTypeTemplate.Code,
                            Description = docTypeTemplate.Description,
                            OrganizationId = org.Id,
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        };
                        context.DocumentTypes.Add(newDocType);
                    }
                }
                await context.SaveChangesAsync();
                Console.WriteLine($"Imported {documentTypes.Count} document types for {allOrgs.Count} organizations.");
            }
            else
            {
                Console.WriteLine("No document types found in DocumentTypes.xlsx.");
            }
        }

        Console.WriteLine("Data import process completed.");
    }

    private static List<Organization> ReadOrganizationsFromExcel(string filePath)
    {
        var organizations = new List<Organization>();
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
                organizations.Add(new Organization
                {
                    Id = Convert.ToInt32(worksheet.Cells[row, 1].Value),
                    Name = worksheet.Cells[row, 2].Value?.ToString()?.Trim() ?? string.Empty,
                    Code = worksheet.Cells[row, 3].Value?.ToString()?.Trim(),
                    Type = (OrganizationType)Convert.ToInt32(worksheet.Cells[row, 4].Value),
                    ParentId = worksheet.Cells[row, 5].Value == null || string.IsNullOrWhiteSpace(worksheet.Cells[row, 5].Value.ToString()) ? (int?)null : Convert.ToInt32(worksheet.Cells[row, 5].Value)
                });
            }
        }

        return organizations;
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