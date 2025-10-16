using System.ComponentModel.DataAnnotations;

namespace DigitalArchive.Core.Entities;

/// <summary>
/// کلاس نوع سند - مدیریت انواع مختلف اسناد
/// این کلاس برای تعریف انواع مختلف اسنادی که در سیستم قابل اسکن و بایگانی هستند استفاده می‌شود
/// </summary>
public class DocumentType
{
    /// <summary>
    /// شناسه یکتای نوع سند
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// نام نوع سند
    /// </summary>
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// کد نوع سند (اختیاری)
    /// </summary>
    [StringLength(50)]
    public string? Code { get; set; }

    /// <summary>
    /// توضیحات نوع سند (اختیاری)
    /// </summary>
    [StringLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// شناسه سازمان مالک این نوع سند
    /// </summary>
    public int OrganizationId { get; set; }

    /// <summary>
    /// سازمان مالک این نوع سند
    /// </summary>
    public Organization Organization { get; set; } = null!;

    /// <summary>
    /// وضعیت فعال بودن نوع سند
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// تاریخ ایجاد نوع سند
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// اسناد از این نوع
    /// </summary>
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}