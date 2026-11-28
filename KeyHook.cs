using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace AbDoFranco
{
    public class KeyHook : IDisposable
    {
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;
        private const uint KEYEVENTF_KEYUP = 0x0002;
        private const uint KEYEVENTF_UNICODE = 0x0004;
        private const uint INPUT_KEYBOARD = 1;
        private static readonly IntPtr Marker = new IntPtr(0x0AB0F7A9);

        private delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct KBDLLHOOKSTRUCT
        {
            public uint vkCode; public uint scanCode; public uint flags; public uint time; public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk; public ushort wScan; public uint dwFlags; public uint time; public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx; public int dy; public uint mouseData; public uint dwFlags; public uint time; public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct InputUnion
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type; public InputUnion u;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll")]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr GetModuleHandle(string name);
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")]
        private static extern short GetKeyState(int vKey);
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("user32.dll")]
        private static extern IntPtr GetKeyboardLayout(uint idThread);
        [DllImport("user32.dll")]
        private static extern int ToUnicodeEx(uint wVirtKey, uint wScanCode, byte[] lpKeyState,
            [Out, MarshalAs(UnmanagedType.LPWStr, SizeConst = 8)] StringBuilder pwszBuff, int cchBuff, uint wFlags, IntPtr dwhkl);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        private IntPtr _hook = IntPtr.Zero;
        private HookProc _proc;
        private readonly StringBuilder _buf = new StringBuilder();

        public event Action<string, string> Converted;

        public void Start()
        {
            _proc = Callback;
            using (Process p = Process.GetCurrentProcess())
            using (ProcessModule m = p.MainModule)
                _hook = SetWindowsHookEx(WH_KEYBOARD_LL, _proc, GetModuleHandle(m.ModuleName), 0);
        }

        public void Dispose()
        {
            if (_hook != IntPtr.Zero) { UnhookWindowsHookEx(_hook); _hook = IntPtr.Zero; }
        }

        private IntPtr Callback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && Franco.Enabled && (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN))
            {
                try
                {
                    KBDLLHOOKSTRUCT k = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
                    if (k.dwExtraInfo != Marker && Handle(k)) return (IntPtr)1;
                }
                catch { _buf.Clear(); }
            }
            return CallNextHookEx(_hook, nCode, wParam, lParam);
        }

        private static bool IsArabic(char c)
        {
            if (c == '\u060C' || c == '\u061B' || c == '\u061F') return false;
            return (c >= '\u0621' && c <= '\u065F') || c == '\u0640' || (c >= '\u0670' && c <= '\u06D3');
        }

        private static bool IsDelimiter(char c)
        {
            return char.IsWhiteSpace(c) || char.IsPunctuation(c) || c == '\u060C' || c == '\u061B' || c == '\u061F' || c == '\r' || c == '\n';
        }

        private bool Handle(KBDLLHOOKSTRUCT k)
        {
            uint vk = k.vkCode;
            // modifiers alone: ignore
            if (vk == 0x10 || vk == 0x11 || vk == 0x12 || (vk >= 0xA0 && vk <= 0xA5) || vk == 0x14 || vk == 0x5B || vk == 0x5C)
                return false;

            if (vk == 0x08) // backspace
            {
                if (_buf.Length > 0) _buf.Length--;
                return false;
            }

            if ((GetAsyncKeyState(0x11) & 0x8000) != 0 || (GetAsyncKeyState(0x12) & 0x8000) != 0 || vk == 0x5B)
            {
                _buf.Clear();
                return false;
            }

            char ch;
            if (vk == 0xE7) // unicode packet (text typed by other programs)
            {
                ch = (char)k.scanCode;
            }
            else
            {
                byte[] state = new byte[256];
                if ((GetAsyncKeyState(0x10) & 0x8000) != 0) state[0x10] = 0x80;
                if ((GetKeyState(0x14) & 1) != 0) state[0x14] = 1;
                uint pid;
                uint tid = GetWindowThreadProcessId(GetForegroundWindow(), out pid);
                IntPtr hkl = GetKeyboardLayout(tid);
                StringBuilder sb = new StringBuilder(8);
                int r = ToUnicodeEx(vk, k.scanCode, state, sb, 8, 4, hkl);
                if (r <= 0 || sb.Length == 0)
                {
                    // arrows, home, end, delete, escape, dead keys: end the word
                    _buf.Clear();
                    return false;
                }
                ch = sb[0];
            }

            if (IsArabic(ch))
            {
                _buf.Append(ch);
                return false;
            }

            if (_buf.Length > 0 && IsDelimiter(ch))
            {
                string arabic = _buf.ToString();
                _buf.Clear();
                string franco = Franco.ConvertWord(arabic);
                string tail = Franco.ConvertPunct(ch);
                Replace(arabic.Length, franco, tail, ch, vk);
                Action<string, string> h = Converted;
                if (h != null) h(arabic, franco);
                return true;
            }

            _buf.Clear();
            return false;
        }

        private static INPUT KeyVk(ushort vk, bool up)
        {
            INPUT i = new INPUT();
            i.type = INPUT_KEYBOARD;
            i.u.ki.wVk = vk;
            i.u.ki.dwFlags = up ? KEYEVENTF_KEYUP : 0;
            i.u.ki.dwExtraInfo = Marker;
            return i;
        }

        private static INPUT KeyUni(char c, bool up)
        {
            INPUT i = new INPUT();
            i.type = INPUT_KEYBOARD;
            i.u.ki.wScan = c;
            i.u.ki.dwFlags = KEYEVENTF_UNICODE | (up ? KEYEVENTF_KEYUP : 0);
            i.u.ki.dwExtraInfo = Marker;
            return i;
        }

        private void Replace(int backspaces, string franco, string tail, char original, uint vk)
        {
            List<INPUT> list = new List<INPUT>();
            for (int i = 0; i < backspaces; i++)
            {
                list.Add(KeyVk(0x08, false));
                list.Add(KeyVk(0x08, true));
            }
            foreach (char c in franco)
            {
                list.Add(KeyUni(c, false));
                list.Add(KeyUni(c, true));
            }
            if (original == '\r' || original == '\n')
            {
                list.Add(KeyVk(0x0D, false));
                list.Add(KeyVk(0x0D, true));
            }
            else if (original == '\t')
            {
                list.Add(KeyVk(0x09, false));
                list.Add(KeyVk(0x09, true));
            }
            else
            {
                foreach (char c in tail)
                {
                    list.Add(KeyUni(c, false));
                    list.Add(KeyUni(c, true));
                }
            }
            SendInput((uint)list.Count, list.ToArray(), Marshal.SizeOf(typeof(INPUT)));
        }
    }
}
