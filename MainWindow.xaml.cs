using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;

namespace OverlayNote
{
    public partial class MainWindow : Window
    {
        [DllImport("user32.dll")] static extern bool SetWindowDisplayAffinity(IntPtr h, uint a);
        [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint vk);
        [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);

        const uint WDA_EXCLUDEFROMCAPTURE = 0x11;
        const uint MOD_ALT = 1, MOD_CTRL = 2, MOD_NOREPEAT = 0x4000;
        const int WM_HOTKEY = 0x312, GWL_EXSTYLE = -20, WS_EX_TRANSPARENT = 0x20, WS_EX_TOOLWINDOW = 0x80;

        static readonly string NotePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OverlayNote", "note.txt");

        IntPtr hwnd;
        bool clickThrough, loading = true;

        public MainWindow()
        {
            InitializeComponent();
            Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
            Top = 8;
            try { if (File.Exists(NotePath)) Note.Text = File.ReadAllText(NotePath); } catch { }
            loading = false;
            SourceInitialized += OnSource;
            Closed += (s, e) => { UnregisterHotKey(hwnd, 1); UnregisterHotKey(hwnd, 2); UnregisterHotKey(hwnd, 3); };
        }

        void OnSource(object s, EventArgs e)
        {
            hwnd = new WindowInteropHelper(this).Handle;
            if (!SetWindowDisplayAffinity(hwnd, WDA_EXCLUDEFROMCAPTURE))
                MessageBox.Show("Could not exclude window from capture (needs Windows 10 2004+).");
            SetWindowLong(hwnd, GWL_EXSTYLE, GetWindowLong(hwnd, GWL_EXSTYLE) | WS_EX_TOOLWINDOW);
            uint m = MOD_CTRL | MOD_ALT | MOD_NOREPEAT;
            RegisterHotKey(hwnd, 1, m, (uint)KeyInterop.VirtualKeyFromKey(Key.N));
            RegisterHotKey(hwnd, 2, m, (uint)KeyInterop.VirtualKeyFromKey(Key.M));
            RegisterHotKey(hwnd, 3, m, (uint)KeyInterop.VirtualKeyFromKey(Key.Q));
            HwndSource.FromHwnd(hwnd).AddHook(Hook);
        }

        IntPtr Hook(IntPtr h, int msg, IntPtr w, IntPtr l, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                switch (w.ToInt32())
                {
                    case 1: Visibility = Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible; break;
                    case 2:
                        clickThrough = !clickThrough;
                        int ex = GetWindowLong(hwnd, GWL_EXSTYLE);
                        SetWindowLong(hwnd, GWL_EXSTYLE, clickThrough ? ex | WS_EX_TRANSPARENT : ex & ~WS_EX_TRANSPARENT);
                        Card.Opacity = clickThrough ? 0.7 : 1.0;
                        break;
                    case 3: Close(); break;
                }
                handled = true;
            }
            return IntPtr.Zero;
        }

        void Drag(object s, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is TextBox) return;
            try { DragMove(); } catch { }
        }

        void Note_Changed(object s, TextChangedEventArgs e)
        {
            if (loading) return;
            try { Directory.CreateDirectory(Path.GetDirectoryName(NotePath)); File.WriteAllText(NotePath, Note.Text); } catch { }
        }
    }
}
