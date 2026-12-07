using System;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace PigTycoon
{
    // 测试程序（selftest / e2e / uiprobe）共用的异常出口。
    // 以前它们不装任何处理器，WinForms 默认会把未捕获异常悄悄写进 build\debug.log，
    // 测试照样退出码 0——看上去全绿，其实崩过。现在一律打到控制台并以退出码 2 结束。
    internal static class CrashHook
    {
        internal static void Install()
        {
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(OnThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(OnDomainException);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        }

        private static void OnThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            Report("UI", e.Exception);
        }

        private static void OnDomainException(object sender, UnhandledExceptionEventArgs e)
        {
            Report("Domain", e.ExceptionObject as Exception);
        }

        private static void Report(string kind, Exception ex)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("CRASH [" + kind + "] " + (ex == null ? "未知异常" : ex.GetType().FullName + ": " + ex.Message));
            if (ex != null) sb.AppendLine(ex.StackTrace);
            Console.WriteLine(sb.ToString());
            Console.Error.WriteLine(sb.ToString());
            Environment.Exit(2);
        }
    }
}
