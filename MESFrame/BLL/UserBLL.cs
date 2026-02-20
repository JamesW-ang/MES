using System.Collections.Generic;
using MESFrame.DAL;
using MESFrame.Models;

namespace MESFrame.BLL
{
    /// <summary>
    /// 用户业务逻辑层
    /// </summary>
    public static class UserBLL
    {
        public static List<User> GetAllUsers() => UserDAL.GetAllUsers();

        public static bool AddUser(string username, string password, string role, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(username)) { error = "用户名不能为空"; return false; }
            if (string.IsNullOrWhiteSpace(password)) { error = "密码不能为空"; return false; }
            var all = UserDAL.GetAllUsers();
            if (all.Exists(u => u.Username == username.Trim())) { error = "用户名已存在"; return false; }
            bool ok = UserDAL.AddUser(username.Trim(), password, role?.Trim() ?? "操作员");
            if (!ok) error = "新增失败";
            return ok;
        }

        public static bool DeleteUser(int id, out string error)
        {
            error = "";
            var all = UserDAL.GetAllUsers();
            var u = all.Find(x => x.Id == id);
            if (u == null) { error = "用户不存在"; return false; }
            if (u.Username == "admin") { error = "不能删除管理员账号"; return false; }
            bool ok = UserDAL.DeleteUser(id);
            if (!ok) error = "删除失败";
            return ok;
        }

        public static bool UpdatePassword(int id, string newPassword, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(newPassword)) { error = "新密码不能为空"; return false; }
            bool ok = UserDAL.UpdatePassword(id, newPassword);
            if (!ok) error = "修改失败";
            return ok;
        }

        public static bool UpdateRole(int id, string role, out string error)
        {
            error = "";
            var u = UserDAL.GetAllUsers().Find(x => x.Id == id);
            if (u == null) { error = "用户不存在"; return false; }
            if (u.Username == "admin" && role != "管理员") { error = "不能降低管理员等级"; return false; }
            bool ok = UserDAL.UpdateRole(id, role?.Trim() ?? "操作员");
            if (!ok) error = "修改失败";
            return ok;
        }
    }
}
