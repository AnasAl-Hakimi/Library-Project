using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DTO.Enums
{
    public enum FineStatus : byte
    {
        Unpaid = 1,
        Paid = 2,
        Waived = 3
    }


    public static class FineStatusGetter
    {
        public static Dictionary<int,string> GetAllFineStatus()
        {
            Dictionary<int,string> fineStatus= new Dictionary<int,string>();
            fineStatus.Add(1, "Unpaid");
            fineStatus.Add(2, "Paid");
            fineStatus.Add(3, "Waived");
            return fineStatus;
        }

        public static string GetFineStatusByID(int ID)
        {
            switch(ID)
            {
                case 1:
                    return "Unpaid";
                case 2:
                    return "Paid";
                case 3:
                    return "Waived";
                default:
                    return null;
            }

        }
    }

}
