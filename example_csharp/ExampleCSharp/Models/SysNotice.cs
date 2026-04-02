using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExampleCSharp.Models
{
    /// <summary>
    /// 通知公告表 sys_notice
    /// </summary>
    [Table("sys_notice")]
    public class SysNotice : BaseEntity
    {
        /// <summary>
        /// 公告ID
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long NoticeId { get; set; }

        /// <summary>
        /// 公告标题
        /// </summary>
        [Required(ErrorMessage = "公告标题不能为空")]
        [StringLength(50, ErrorMessage = "公告标题不能超过50个字符")]
        public string NoticeTitle { get; set; } = string.Empty;

        /// <summary>
        /// 公告类型（1通知 2公告）
        /// </summary>
        [Required(ErrorMessage = "公告类型不能为空")]
        public string NoticeType { get; set; } = string.Empty;

        /// <summary>
        /// 公告内容
        /// </summary>
        public string? NoticeContent { get; set; }

        /// <summary>
        /// 公告状态（0正常 1关闭）
        /// </summary>
        [Required]
        public string Status { get; set; } = "0";
    }

    /// <summary>
    /// Base Entity for common fields
    /// </summary>
    public abstract class BaseEntity
    {
        public string? CreateBy { get; set; }
        public DateTime? CreateTime { get; set; }
        public string? UpdateBy { get; set; }
        public DateTime? UpdateTime { get; set; }
        public string? Remark { get; set; }
    }
}
