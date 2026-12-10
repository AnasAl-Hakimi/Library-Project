using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DTO
{
    public class UserDTO
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public bool IsAdmin => !string.IsNullOrEmpty(Role) && Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        public bool IsActive { get; set; }
    }

}
