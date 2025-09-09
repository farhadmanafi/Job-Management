
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace JobsManageMent.Models
    {
        public class JobEntity
        {
            [Key]
            public int Id { get; set; }

            [Required]
            [MaxLength(100)]
            public string Name { get; set; } = null!;  // نام نمایشی Job

            [Required]
            [MaxLength(200)]
            public string JobType { get; set; } = null!;  // نام کامل کلاس + Namespace + اسمبلی

            [Required]
            public bool IsEnabled { get; set; } = true;  // فعال/غیرفعال

            [Required]
            [MaxLength(100)]
            public string CronExpression { get; set; } = null!;  // کران جاب

            public DateTime? LastRunTime { get; set; }  // آخرین اجرای موفق

            [MaxLength(500)]
            public string? Description { get; set; }  // توضیحات اختیاری
        }
    }


