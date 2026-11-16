using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Global
{

    //This Class Will Enable Any Form To Use The Event For Controlling The From Movement From Any Panel
    public class HeaderMovmentHelper
    {
        private Form _frm;

        public HeaderMovmentHelper(Form frm)
        {
            _frm= frm;
        }

        //Panel Header Movement
        
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage( IntPtr hWnd, int Msg,int wParam,int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;


        public void pnlContent_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();   
                SendMessage( _frm.Handle,WM_NCLBUTTONDOWN,HTCAPTION,0);
            }
        }


    }
}
