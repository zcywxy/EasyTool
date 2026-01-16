using System;
using System.Windows.Forms;

namespace EasyTool
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += Application_ThreadException;
            Application.Run(new EasyTool());
        }
        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            HandleException(e.Exception);
        }

        private static void HandleException(Exception ex)
        {
            // 显示用户友好的错误提示
            MessageBox.Show($"程序发生了一个错误。\n错误详情：{ex.Message}", "错误提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
