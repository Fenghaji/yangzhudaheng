using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace PigTycoon
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("zh-CN");

            Application.ThreadException += new ThreadExceptionEventHandler(OnThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(OnDomainException);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                LogCrash("Main", ex);
                MessageBox.Show("程序遇到问题：\r\n" + ex.Message + "\r\n\r\n详细记录已写入 崩溃日志.txt",
                    "养猪大亨", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            LogCrash("UI", e.Exception);
            MessageBox.Show("游戏遇到一个错误：\r\n" + e.Exception.Message +
                "\r\n\r\n存档不受影响。详细记录已写入 崩溃日志.txt",
                "养猪大亨", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // 测试程序（selftest / e2e / uiprobe）共用这个钩子：以前它们不装，未捕获异常会被 WinForms 默认处理器
        // 悄悄写进 build\debug.log，结果测试照样退出码 0、看上去全绿。
        internal static void InstallCrashHook()
        {
            Application.ThreadException += new ThreadExceptionEventHandler(OnThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(OnDomainException);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        }

        private static void OnDomainException(object sender, UnhandledExceptionEventArgs e)
        {
            LogCrash("Domain", e.ExceptionObject as Exception);
        }

        private static void LogCrash(string kind, Exception ex)
        {
            try
            {
                string dir = AppDomain.CurrentDomain.BaseDirectory;
                string path = Path.Combine(dir, "崩溃日志.txt");
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("========== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " [" + kind + "] ==========");
                if (ex != null)
                {
                    sb.AppendLine(ex.GetType().FullName + ": " + ex.Message);
                    sb.AppendLine(ex.StackTrace);
                    Exception inner = ex.InnerException;
                    while (inner != null)
                    {
                        sb.AppendLine("-- 内部异常 --");
                        sb.AppendLine(inner.GetType().FullName + ": " + inner.Message);
                        sb.AppendLine(inner.StackTrace);
                        inner = inner.InnerException;
                    }
                }
                sb.AppendLine();
                File.AppendAllText(path, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }
    }
}
