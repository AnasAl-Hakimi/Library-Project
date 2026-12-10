using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.UI.Global_Classes
{
    public class clsFormat
    {
        public static string DateToShort(short? dt)
        {

            
            if (dt != null)
            {
                return dt.Value.ToString();
            } 
            else
            {
                return "";
            }
        }

    }
}
