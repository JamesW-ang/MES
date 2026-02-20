using System;
using System.Windows.Forms;
using MESFrame.Forms;
using MESFrame.DAL;
using MESFrame.Common;

namespace MESFrame
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 全局异常处理
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                Logger.Fatal("未处理的线程异常", e.Exception, "System");
                MessageBox.Show($"发生未处理的异常:\n{e.Exception.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                    Logger.Fatal("未处理的应用程序域异常", ex, "System");
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            try
            {
                Logger.Info("MES系统启动", null, "System");
                
                // 初始化数据库
                DatabaseHelper.InitializeDatabase();
                
                // 显示登录窗体
                LoginForm loginForm = new LoginForm();
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // 登录成功，显示主窗体
                    MainForm mainForm = new MainForm(loginForm.Username, loginForm.UserRole);
                    Application.Run(mainForm);
                }
            }
            catch (Exception ex)
            {
                Logger.Fatal("程序启动失败", ex, "System");
                MessageBox.Show($"程序启动失败:\n{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
