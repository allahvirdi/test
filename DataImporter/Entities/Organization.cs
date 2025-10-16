using System.ComponentModel.DataAnnotations;

namespace DigitalArchive.Core.Entities;

/// <summary>
/// کلاس سازمان - مدیریت ساختار سلسله مراتبی سازمان‌ها
/// این کلاس شامل وزارت، ادارات کل استان‌ها و مناطق آموزش و پرورش است
/// </summary>
public class Organization
{
    /// <summary>
    /// شناسه یکتای سازمان
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// نام سازمان
    /// </summary>
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// کد سازمان (اختیاری)
    /// </summary>
    [StringLength(50)]
    public string? Code { get; set; }

    /// <summary>
    /// نوع سازمان (وزارت، استان، منطقه)
    /// </summary>
    public OrganizationType Type { get; set; }

    /// <summary>
    /// شناسه سازمان والد (برای ایجاد سلسله مراتب)
    /// </summary>
    public int? ParentId { get; set; }

    /// <summary>
    /// سازمان والد
    /// </summary>
    public Organization? Parent { get; set; }

    /// <summary>
    /// آدرس سازمان (اختیاری)
    /// </summary>
    [StringLength(500)]
    public string? Address { get; set; }

    /// <summary>
    /// شماره تلفن سازمان (اختیاری)
    /// </summary>
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// آدرس ایمیل سازمان (اختیاری)
    /// </summary>
    [StringLength(100)]
    public string? Email { get; set; }

    /// <summary>
    /// وضعیت فعال بودن سازمان
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// تاریخ ایجاد سازمان
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// سازمان‌های زیرمجموعه
    /// </summary>
    public ICollection<Organization> Children { get; set; } = new List<Organization>();

    /// <summary>
    /// کاربران این سازمان
    /// </summary>
    public ICollection<User> Users { get; set; } = new List<User>();

    /// <summary>
    /// پرسنل این سازمان
    /// </summary>
    public ICollection<Personnel> Personnel { get; set; } = new List<Personnel>();

    /// <summary>
    /// اسناد این سازمان
    /// </summary>
    public ICollection<Document> Documents { get; set; } = new List<Document>();

    /// <summary>
    /// انواع اسناد این سازمان
    /// </summary>
    public ICollection<DocumentType> DocumentTypes { get; set; } = new List<DocumentType>();
}

/// <summary>
/// انواع سازمان‌ها در سیستم
/// </summary>
public enum OrganizationType
{
    /// <summary>
    /// وزارت آموزش و پرورش
    /// </summary>
    Ministry = 1,

    /// <summary>
    /// اداره کل استان
    /// </summary>
    Province = 2,

    /// <summary>
    /// منطقه آموزش و پرورش
    /// </summary>
    Region = 3
}