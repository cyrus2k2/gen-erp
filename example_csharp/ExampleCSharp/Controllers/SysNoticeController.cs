using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ExampleCSharp.Models;

namespace ExampleCSharp.Controllers
{
    /// <summary>
    /// 公告 信息操作处理
    /// </summary>
    [ApiController]
    [Route("system/notice")]
    // [Authorize] // Assuming you will configure JWT or similar authentication
    public class SysNoticeController : ControllerBase
    {
        // Mocking a service dependency for demonstration purposes
        private readonly ISysNoticeService _noticeService;

        public SysNoticeController(ISysNoticeService noticeService)
        {
            _noticeService = noticeService;
        }

        /// <summary>
        /// 获取通知公告列表
        /// </summary>
        [HttpGet("list")]
        // [Authorize(Policy = "system:notice:list")]
        public async Task<IActionResult> List([FromQuery] SysNotice notice)
        {
            // In a real application, you would implement pagination here
            var list = await _noticeService.SelectNoticeListAsync(notice);
            return Ok(new { code = 200, rows = list, total = list.Count, msg = "操作成功" });
        }

        /// <summary>
        /// 根据通知公告编号获取详细信息
        /// </summary>
        [HttpGet("{noticeId}")]
        // [Authorize(Policy = "system:notice:query")]
        public async Task<IActionResult> GetInfo(long noticeId)
        {
            var data = await _noticeService.SelectNoticeByIdAsync(noticeId);
            return Ok(new { code = 200, data = data, msg = "操作成功" });
        }

        /// <summary>
        /// 新增通知公告
        /// </summary>
        [HttpPost]
        // [Authorize(Policy = "system:notice:add")]
        public async Task<IActionResult> Add([FromBody] SysNotice notice)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Get current username from User.Identity.Name or Claims
            notice.CreateBy = User.Identity?.Name ?? "admin";

            var result = await _noticeService.InsertNoticeAsync(notice);
            return result > 0 ? Ok(new { code = 200, msg = "操作成功" }) : StatusCode(500, new { code = 500, msg = "新增失败" });
        }

        /// <summary>
        /// 修改通知公告
        /// </summary>
        [HttpPut]
        // [Authorize(Policy = "system:notice:edit")]
        public async Task<IActionResult> Edit([FromBody] SysNotice notice)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            notice.UpdateBy = User.Identity?.Name ?? "admin";

            var result = await _noticeService.UpdateNoticeAsync(notice);
            return result > 0 ? Ok(new { code = 200, msg = "操作成功" }) : StatusCode(500, new { code = 500, msg = "修改失败" });
        }

        /// <summary>
        /// 删除通知公告
        /// </summary>
        [HttpDelete("{noticeIds}")]
        // [Authorize(Policy = "system:notice:remove")]
        public async Task<IActionResult> Remove(string noticeIds)
        {
            // Usually we split noticeIds string (e.g. "1,2,3") to a List of long
            var ids = Array.ConvertAll(noticeIds.Split(','), long.Parse);
            var result = await _noticeService.DeleteNoticeByIdsAsync(ids);

            return result > 0 ? Ok(new { code = 200, msg = "操作成功" }) : StatusCode(500, new { code = 500, msg = "删除失败" });
        }
    }

    /// <summary>
    /// Mocking the Service Interface for demonstration
    /// </summary>
    public interface ISysNoticeService
    {
        Task<List<SysNotice>> SelectNoticeListAsync(SysNotice notice);
        Task<SysNotice> SelectNoticeByIdAsync(long noticeId);
        Task<int> InsertNoticeAsync(SysNotice notice);
        Task<int> UpdateNoticeAsync(SysNotice notice);
        Task<int> DeleteNoticeByIdsAsync(long[] noticeIds);
    }
}
