using System;
using System.Windows.Forms;

namespace CaptureApp
{
    internal static class Program
    {
        // 主程序以 "-run" 参数启动，原版不解析参数，保持一致
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
