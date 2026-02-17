using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB_2
{
    public partial class Form5 : Form
    {
        public enum MenuFlags
        {
            MF_BYCOMMAND = 0x00000000,
            MF_BYPOSITION = 0x00000400,
        }
        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd,
        int bRevert);
        [DllImport("user32.dll")]
        private static extern int GetMenuItemCount(IntPtr hMenu);
        [DllImport("user32.dll")]
        private static extern int RemoveMenu(IntPtr hMenu,
        int Position, MenuFlags uFlags);
        [DllImport("user32.dll")]
        private static extern bool DrawMenuBar(IntPtr hWnd);

        public Form5()
        {
            InitializeComponent();

            IntPtr hSysMenu = GetSystemMenu(this.Handle, 0);
            int menucount = GetMenuItemCount(hSysMenu);
            RemoveMenu(hSysMenu, menucount - 1, MenuFlags.MF_BYPOSITION);
            RemoveMenu(hSysMenu, menucount - 2, MenuFlags.MF_BYPOSITION);
            DrawMenuBar(hSysMenu);
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            SetBounds(Screen.GetWorkingArea(this).Width - Width, Screen.GetWorkingArea(this).Height - Height, Width, Height);
        }
    }
}
