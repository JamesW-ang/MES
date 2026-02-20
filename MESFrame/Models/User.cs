namespace MESFrame.Models
{
    /// <summary>
    /// 用户实体
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "操作员";
        public DateTime CreateTime { get; set; }
        public DateTime? LastLoginTime { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
