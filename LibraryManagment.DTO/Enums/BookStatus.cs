using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DTO.Enums
{
    public enum BookStatus : byte
    {
        Available = 1,
        Borrowed = 2,
        Maintenance = 3
    }
}
