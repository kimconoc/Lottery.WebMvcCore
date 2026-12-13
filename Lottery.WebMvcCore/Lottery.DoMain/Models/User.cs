using Lottery.DoMain.Models.BaseModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lottery.DoMain.Models
{
    public class User : VBaseModel<int>
    {
        public string Account { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpireDate { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsLoginSuccess { get; set; }
        public int UserAgent { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsDaiLy { get; set; }
        public string Hotline { get; set; }
        public int Parent { get; set; }
        public bool? IsAllowCal { get; set; }
    }
    public class UserManagement : VBaseModel<int>
    {
        public string Name { get; set; }
        public string Account { get; set; }
        public DateTime ExpireDate { get; set; }
        public int Status { get; set; }
        public int Parent { get; set; }
        public string Note { get; set; }
        public bool IsDaiLy { get; set; }
        public bool IsAdmin { get; set; }
    }

    /// <summary>Log thao tác trên tài khoản đại lý (API Common/agent-logs).</summary>
    public class UserAgentLogItem
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int LogType { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; }
    }
}
