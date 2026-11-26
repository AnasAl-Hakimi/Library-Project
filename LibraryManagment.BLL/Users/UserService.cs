using LibraryManagment.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagment.DAL;
using System.Data;

namespace LibraryManagment.BLL
{
    public class UserService 
    {
        public static int? Create(UserDTO user)
        {
            if (user == null) return null;
            return UserRepository.CreatedUser(user);
        }
        public static bool Update(UserDTO user)
        {
            if (user == null) return false;
            return UserRepository.UpdateUser(user);
        }
        public static bool Delete(int UserID)
        {
            return UserRepository.DeleteUser(UserID);
        }
        public static UserDTO GetUserByID(int? UserID)
        {
            if (UserID < 1)
                return null;
            return UserRepository.GetUserInfoByID(UserID);
        }

        public static UserDTO GetUserByUsername(string Username)
        {
            if (string.IsNullOrEmpty(Username))
                return null;
            return UserRepository.GetUserInfoByUsername(Username);
        }

        public static UserDTO GetUserByUsernameAndPassword(string Username, string PasswordHash)
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(PasswordHash))
                return null;
            return UserRepository.GetUserInfoByUsernameAndPassword(Username, PasswordHash);
        }

        public static DataTable GetAllUsers()
        {
            return UserRepository.GetAllUsers();
        }

    }
}
