using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LoodsmanUpPdfPlugin
{
    internal sealed class ClientTreeRefreshNotifier
    {
        private const int WindowMessageUser = 0x0400;
        private const int RefreshVersionMessage = WindowMessageUser + 1;
        private const int GetActiveMdiChildMessage = 0x0229;

        private readonly IntPtr _clientWindow;
        private readonly bool _enabled;
        private readonly int _delayMilliseconds;
        private int _hasPendingChanges;

        public ClientTreeRefreshNotifier(
            IntPtr clientWindow
            )
        {
            _clientWindow = clientWindow;            
        }

        public void MarkDataChanged()
        {
            if (_enabled) Interlocked.Exchange(ref _hasPendingChanges, 1);
        }

        public void RefreshPendingAfterWindowClosed()
        {
            if (!_enabled || Interlocked.Exchange(ref _hasPendingChanges, 0) == 0) return;

            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    if (_delayMilliseconds > 0) Thread.Sleep(_delayMilliseconds);
                    RefreshClientTree();
                }
                catch
                {
                    // Обновление интерфейса не должно менять результат основной операции.
                }
            });
        }

        private void RefreshClientTree()
        {
            Process process = Process.GetCurrentProcess();
            uint processId = unchecked((uint)process.Id);
            List<IntPtr> roots = new List<IntPtr>();
            AddWindow(roots, _clientWindow, processId);
            AddWindow(roots, process.MainWindowHandle, processId);

            IntPtr foreground = GetForegroundWindow();
            AddWindow(roots, foreground, processId);

            foreach (IntPtr root in roots)
            {
                if (TryNotifyActiveMdiChild(root)) return;
            }

            // ClientHandle в разных версиях клиента может указывать либо на
            // главное окно, либо непосредственно на MDI-окно документа.
            foreach (IntPtr root in roots)
            {
                if (PostMessage(root, RefreshVersionMessage, IntPtr.Zero, IntPtr.Zero)) return;
            }
        }

        private static void AddWindow(ICollection<IntPtr> windows, IntPtr handle, uint processId)
        {
            if (handle == IntPtr.Zero || windows.Contains(handle)) return;

            uint ownerProcessId;
            GetWindowThreadProcessId(handle, out ownerProcessId);
            if (ownerProcessId == processId) windows.Add(handle);
        }

        private static bool TryNotifyActiveMdiChild(IntPtr root)
        {
            IntPtr mdiClient = FindWindowEx(root, IntPtr.Zero, "MDIClient", null);
            if (mdiClient == IntPtr.Zero) return false;

            IntPtr activeChild;
            IntPtr sendResult = SendMessageTimeout(
                mdiClient,
                GetActiveMdiChildMessage,
                IntPtr.Zero,
                IntPtr.Zero,
                SendMessageTimeoutFlags.AbortIfHung | SendMessageTimeoutFlags.Block,
                200,
                out activeChild);

            return sendResult != IntPtr.Zero && activeChild != IntPtr.Zero &&
                   PostMessage(activeChild, RefreshVersionMessage, IntPtr.Zero, IntPtr.Zero);
        }

        [Flags]
        private enum SendMessageTimeoutFlags : uint
        {
            Block = 0x0001,
            AbortIfHung = 0x0002
        }

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool PostMessage(
            IntPtr window,
            int message,
            IntPtr parameter,
            IntPtr data);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr FindWindowEx(
            IntPtr parent,
            IntPtr childAfter,
            string className,
            string windowName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessageTimeout(
            IntPtr window,
            int message,
            IntPtr parameter,
            IntPtr data,
            SendMessageTimeoutFlags flags,
            uint timeout,
            out IntPtr result);
    }
}
