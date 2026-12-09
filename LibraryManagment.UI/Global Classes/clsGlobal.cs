using LibraryManagment.DTO;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.UI.Global
{
    public class clsGlobal
    {

        public static UserDTO CurrentUser = null;

        public static string ComputeHash(string Password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashbyte = sha256.ComputeHash(Encoding.UTF8.GetBytes(Password));
                return BitConverter.ToString(hashbyte).Replace("-", "").ToLower();
            }
        }
        public static void WriteInRegister(string valueName, string valueData)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\Library Managment";
            try
            {
                Registry.SetValue(keyPath, valueName, valueData, RegistryValueKind.String);
            }
            catch (Exception)
            {

            }
        }

        public static void DeleteInRegister(string valueName)
        {
            string keyPath = @"SOFTWARE\Library Managment";

            try
            {

                using (RegistryKey basekey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64))
                {
                    using (RegistryKey key = basekey.OpenSubKey(keyPath, true))
                    {
                        if (key != null)
                        {
                            key.DeleteValue(valueName);

                        }
                    }
                }

            }
            catch (Exception)
            {
            }
        }



        





    }

}

